# EjectGetterGenerator

Single Roslyn component DLL chứa **2 thành phần** cho `Electron.Eject`:

1. **Source generator** (`GetterGenerator.cs`) — emit partial getter cho method
   gắn `[Getter]`, body resolve qua `EjectService<T>` / `EjectService<TKey, T>`.
2. **Diagnostic analyzer + CodeFix** (`InjectFieldAnalyzer.cs`,
   `AddReadonlyCodeFix.cs`) — surface field-level `[Inject]` rule trong IDE
   trước khi IL Post Processor chạy.

## Diagnostic rule (analyzer)

| ID       | Rule                                         | CodeFix              |
|----------|----------------------------------------------|----------------------|
| EJECT001 | static [Inject] field on non-static class    | —                    |
| EJECT002 | [Inject] field missing `readonly`            | Add `readonly`       |
| EJECT011 | [Inject] combined with [SerializeField]      | —                    |
| EJECT012 | [Inject] field with initializer              | —                    |
| EJECT013 | const field marked [Inject]                  | —                    |

ID khớp 1-1 với `EjectILPostProcessor` → squiggle IDE và lỗi build cùng mã.
`EJECT009` / `EJECT010` cần IL analysis nên vẫn weaver-only.

## Build

```pwsh
dotnet build -c Release
```

Output: `bin/Release/netstandard2.0/EjectGetterGenerator.dll`.

## Install

Copy DLL ra `../../SourceGenerator/EjectGetterGenerator.dll` (overwrite).
`.meta` đã có sẵn với label `RoslynAnalyzer` — không cần đổi.
