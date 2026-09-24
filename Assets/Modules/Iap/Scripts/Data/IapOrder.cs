namespace Games.Modules.Iap
{
    public sealed class IapOrder
    {
        public string ProductId { get; }
        public string TransactionId { get; }
        public string Receipt { get; }
        public decimal LocalizedPrice { get; }
        public string Currency { get; }
        public bool NonConsumable { get; }
        public object BackendHandle { get; }

        public IapOrder(string productId, string transactionId, string receipt, decimal localizedPrice,
            string currency, bool nonConsumable, object backendHandle = null)
        {
            ProductId = productId;
            TransactionId = transactionId;
            Receipt = receipt;
            LocalizedPrice = localizedPrice;
            Currency = currency;
            NonConsumable = nonConsumable;
            BackendHandle = backendHandle;
        }
    }
}
