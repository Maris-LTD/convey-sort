using System;
using Games.Core.Economy;

namespace Games.Core.Ui
{
    public interface IShopItem
    {
        void Bind(string productId, PurchaseWhere where, Action onPurchased);
    }
}
