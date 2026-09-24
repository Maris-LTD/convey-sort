namespace Games.Modules.Iap
{
    public readonly struct IapFailure
    {
        public readonly string ProductId;
        public readonly IapFailReason Reason;
        public readonly string BackendReason;
        public readonly string Details;

        public IapFailure(string productId, IapFailReason reason, string backendReason, string details)
        {
            ProductId = productId;
            Reason = reason;
            BackendReason = backendReason;
            Details = details;
        }
    }
}
