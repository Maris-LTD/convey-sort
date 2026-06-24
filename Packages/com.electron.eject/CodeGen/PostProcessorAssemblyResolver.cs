using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Unity.CompilationPipeline.Common.ILPostProcessing;

namespace Electron.Eject.CodeGen
{
    // Assembly resolver dành cho ILPostProcessor.
    // Unity ILPP không expose system assembly trực tiếp — phải tự đọc PE từ reference paths.
    internal sealed class PostProcessorAssemblyResolver : IAssemblyResolver
    {
        private readonly string[] _references;
        private readonly ConcurrentDictionary<string, AssemblyDefinition> _cache = new();
        private readonly ICompiledAssembly _compiledAssembly;
        private AssemblyDefinition _selfAssembly;

        public PostProcessorAssemblyResolver(ICompiledAssembly compiledAssembly)
        {
            _compiledAssembly = compiledAssembly;
            _references = compiledAssembly.References;
        }

        public void Dispose()
        {
            foreach (var asm in _cache.Values)
                asm?.Dispose();
            _cache.Clear();
        }

        public AssemblyDefinition Resolve(AssemblyNameReference name) => Resolve(name, new ReaderParameters(ReadingMode.Deferred));

        public AssemblyDefinition Resolve(AssemblyNameReference name, ReaderParameters parameters)
        {
            // Self-assembly: ưu tiên trả về AssemblyDefinition đã load từ in-memory PE
            // để tránh đọc lại file (file có thể chưa tồn tại trên disk khi ILPP chạy).
            if (_selfAssembly != null && name.Name == _compiledAssembly.Name)
                return _selfAssembly;

            return _cache.GetOrAdd(name.Name, asmName =>
            {
                var path = FindFile(asmName);
                if (path == null) return null;

                parameters.AssemblyResolver = this;

                var pe = new MemoryStream(File.ReadAllBytes(path));
                var pdbPath = Path.ChangeExtension(path, ".pdb");
                if (File.Exists(pdbPath))
                {
                    parameters.ReadSymbols = true;
                    parameters.SymbolStream = new MemoryStream(File.ReadAllBytes(pdbPath));
                }

                return AssemblyDefinition.ReadAssembly(pe, parameters);
            });
        }

        public void AddSelfAssembly(AssemblyDefinition assembly)
        {
            _selfAssembly = assembly;
        }

        private string FindFile(string name)
        {
            // Match theo basename (không extension).
            var dll = _references.FirstOrDefault(r => Path.GetFileNameWithoutExtension(r) == name);
            if (dll != null && File.Exists(dll)) return dll;

            // Một số reference có suffix .exe (ít gặp) — fallback:
            var exe = _references.FirstOrDefault(r =>
                string.Equals(Path.GetFileNameWithoutExtension(r), name, StringComparison.OrdinalIgnoreCase));
            return exe != null && File.Exists(exe) ? exe : null;
        }
    }
}