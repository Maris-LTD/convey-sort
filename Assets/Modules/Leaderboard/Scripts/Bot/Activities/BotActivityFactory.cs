namespace Games.Modules.Leaderboard
{
    public static class BotActivityFactory
    {
        private static readonly ABaseBotActivity Configurable = new ConfigurableActivity();
        private static readonly ABaseBotActivity Shadow = new ShadowActivity();
        private static readonly ABaseBotActivity Nemesis = new NemesisActivity();
        private static readonly ABaseBotActivity Dead = new DeadActivity();

        public static ABaseBotActivity GetActivity(BotActivity activity)
        {
            return activity switch
            {
                BotActivity.Shadow => Shadow,
                BotActivity.Nemesis => Nemesis,
                _ => Configurable
            };
        }
    }
}
