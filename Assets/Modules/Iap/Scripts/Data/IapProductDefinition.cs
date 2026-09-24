namespace Games.Modules.Iap
{
    public readonly struct IapProductDefinition
    {
        public readonly string Id;
        public readonly bool OneTime;

        public IapProductDefinition(string id, bool oneTime)
        {
            Id = id;
            OneTime = oneTime;
        }
    }
}
