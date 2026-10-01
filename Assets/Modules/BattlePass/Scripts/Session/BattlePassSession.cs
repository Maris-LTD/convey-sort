using System;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassSession
    {
        private readonly BattlePassSaveRepository _repository;
        private readonly IBattlePassConfigSource _config;
        private BattlePassSaveData _save;

        public BattlePassSession(BattlePassSaveRepository repository, IBattlePassConfigSource config)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public event Action Changed;

        public BattlePassSaveData Save => _save ??= _repository.Load();

        public BattlePassConfig Config => _config.Current;

        public void Commit()
        {
            _repository.Save(Save);
            NotifyChanged();
        }

        public void Reload()
        {
            _save = null;
            NotifyChanged();
        }

        public void NotifyChanged() => Changed?.Invoke();
    }
}
