using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public interface ILevelBalanceService
    {
        LevelData ResolveLevel(LevelData levelData)
        {
            return levelData;
        }
    }

    public class LevelBalanceService : ILevelBalanceService
    {
        private readonly ILevelBalanceConfigSource _source;
        private readonly ILevelBalanceConfigParser _parser;
        private readonly ILevelBalanceStrategyFactory _factory;
        private readonly ILevelBalanceContext _context;
        private readonly ILevelBalanceStore _store;

        private LevelBalanceConfig _config;
        private int _loadedVersion = -1;

        public LevelBalanceService(ILevelBalanceConfigSource source, ILevelBalanceConfigParser parser,
            ILevelBalanceStrategyFactory factory, ILevelBalanceContext context, ILevelBalanceStore store)
        {
            _source = source;
            _parser = parser;
            _factory = factory;
            _context = context;
            _store = store;
        }

        public LevelData ResolveLevel(LevelData levelData)
        {
            var restored = TryRestore();
            if (restored != null) return restored;

            var entry = ResolveEntry();
            if (entry == null)
            {
                if (LevelBalanceLog.Enabled)
                    LevelBalanceLog.Warn($"Level {_context.Level}: không có config -> giữ nguyên level");
                return levelData;
            }

            if (LevelBalanceLog.Enabled)
                LevelBalanceLog.Log($"Level {_context.Level}, {LevelBalanceConfig.DescribeAttempt(_context.AttemptIndex)} -> {entry}");

            var strategy = _factory.Resolve(entry);
            if (strategy == null) return levelData;

            var resolved = strategy.ResolveLevel(levelData);
            Persist(levelData, resolved);
            return resolved;
        }

        // Chỉ khôi phục ở lần vào level đầu tiên của phiên: người chơi bấm try again trong phiên phải
        // nhận board mới theo bảng config, còn thoát/kill app rồi vào lại thì phải thấy đúng board cũ.
        private LevelData TryRestore()
        {
            if (_store == null || !_context.IsSessionStart) return null;
            if (!_store.TryLoad(_context.Level, out var snapshot)) return null;

            if (LevelBalanceLog.Enabled)
                LevelBalanceLog.Log($"Level {_context.Level}: khôi phục board đã lưu ({LevelBalanceConfig.DescribeAttempt(snapshot.attemptIndex)})");

            return snapshot.levelData;
        }

        private void Persist(LevelData source, LevelData resolved)
        {
            if (_store == null) return;

            if (resolved == null || ReferenceEquals(resolved, source))
            {
                _store.Clear();
                return;
            }

            _store.Save(_context.Level, _context.AttemptIndex, resolved);
        }

        private LevelBalanceEntry ResolveEntry()
        {
            EnsureLoaded();
            return _config?.Resolve(_context.Level, _context.AttemptIndex);
        }

        private void EnsureLoaded()
        {
            int version = _source.Version;
            if (_loadedVersion == version) return;

            _loadedVersion = version;

            var raw = _source.GetRawConfig();
            if (LevelBalanceLog.Enabled)
                LevelBalanceLog.Log($"Raw config: {raw}");

            _config = _parser.Parse(raw);

            if (_config == null)
            {
                LevelBalanceLog.Warn("Config rỗng hoặc sai format -> module tắt");
                return;
            }

            if (LevelBalanceLog.Enabled)
                LevelBalanceLog.Log($"Đã load config: {_config.RangeCount} khoảng level x {_config.RetryCount} lượt retry");
        }
    }
}
