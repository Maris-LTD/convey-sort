namespace MNV
{
    public interface IHoldOnResourceBehaviour
    {
        void OnShow();
        bool ShouldShow();
        int GetQuantity();
    }
}
