using System.Collections.Generic;
using System.Linq;

namespace BallSort.Gameplay
{
    public class HolderCompletion
    {
        public bool IsCompleted(IReadOnlyList<Mover> movers, IReadOnlyList<IHolderModifier> modifiers, bool isContinue)
        {
            if (isContinue) return false;

            if (movers.Count == 0) return false;

            if (movers.Any(m => m == null)) return false;

            // Ball có khoá độc quyền khác holder thì holder này không phải chỗ của nó, dù màu đã đồng nhất.
            // Luật reception chặn được lúc ball bay vào, nhưng KHÔNG chặn được ball đổi bản chất khi đã nằm
            // trong holder — camo lột ra Star là đúng trường hợp đó, và nếu bỏ qua thì một park thường đầy
            // star ball sẽ được tính là xong, người chơi qua màn mà không cần dùng tới Star holder.
            if (ExclusiveKeys.HasMismatch(movers, modifiers)) return false;

            // ColorMatchId chứ không phải ColorId: camo ball chỉ hoàn thành cùng camo ball, ball thường
            // cùng colorId (kể cả ball vừa lột ra đúng màu ngụy trang) không được tính chung.
            int firstColor = movers[0].ColorMatchId;
            foreach (var mover in movers)
            {
                if (mover.ColorMatchId != firstColor)
                    return false;
            }

            bool defaultResult = true;
            foreach (var modifier in modifiers)
            {
                defaultResult = modifier.ModifyIsCompleted(defaultResult);
            }
            
            return defaultResult;
        }
    }
}