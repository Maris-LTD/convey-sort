using System.Collections.Generic;

namespace Games.Modules.Shop
{
    public interface IMiniShopPackProvider
    {
        /// <summary>
        /// Lấy danh sách pack IDs cần hiển thị ban đầu trong MiniShop.
        /// Logic: Tìm 4 pack có giá trị (EV) gần nhất với pack cuối cùng user đã mua,
        /// chỉ tính những pack mà IPackBehaviour.ValidateActiveSelf() cho phép.
        /// </summary>
        /// <param name="availablePacks">Tất cả ShopItems có sẵn trong scene</param>
        /// <returns>Danh sách pack IDs cần show ban đầu</returns>
        List<string> GetInitialPackIds(List<ShopItem> availablePacks);
    }
}