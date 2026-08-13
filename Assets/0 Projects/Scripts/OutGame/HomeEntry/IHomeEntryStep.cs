using System.Collections;

namespace BallSort.OutGame.HomeEntry
{
    public interface IHomeEntryStep
    {
        IEnumerator Run();

        // Gọi khi sequence bị huỷ giữa chừng (page tắt / đổi scene).
        // Step nào đang giữ overlay, guard, lock... phải tự nhả ở đây.
        void Abort();
    }
}
