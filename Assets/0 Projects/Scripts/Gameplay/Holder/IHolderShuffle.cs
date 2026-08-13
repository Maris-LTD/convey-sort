using System;
using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public interface IHolderShuffle
    {
        void Execute(List<Mover> movers, int columns, Action onComplete = null);

        /// <summary>
        /// Còn ít nhất hai khối tráo được hay không. Cụm Chained khoá các hàng của nó thành MỘT khối, nên
        /// một Park mà toàn bộ các hàng thuộc cùng một cụm sẽ trả về false — Shuffle booster phải từ chối
        /// target đó thay vì bị tiêu mà không đổi gì.
        /// </summary>
        bool CanExecute(List<Mover> movers, int columns);
    }
}