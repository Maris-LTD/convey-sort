namespace Games.Modules.BattlePass.Tests
{
    public static class TestConfigs
    {
        public static BattlePassConfig Create(string stageCosts, string rewards = "") =>
            BattlePassConfigParser.Parse(30, "1,3,5", stageCosts, "10,50", rewards);

        public static BattlePassSaveData ActiveSave(int anchorStage = 0, int keysSinceAnchor = 0, bool premium = false)
        {
            var save = new BattlePassSaveData();
            save.StartSeason(202609);
            save.anchorStage = anchorStage;
            save.keysSinceAnchor = keysSinceAnchor;
            save.premium = premium;
            return save;
        }
    }
}
