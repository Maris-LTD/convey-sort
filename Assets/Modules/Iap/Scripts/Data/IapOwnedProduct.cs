namespace Games.Modules.Iap
{
    public readonly struct IapOwnedProduct
    {
        public readonly string ProductId;
        public readonly string Receipt;

        public IapOwnedProduct(string productId, string receipt)
        {
            ProductId = productId;
            Receipt = receipt;
        }
    }
}
