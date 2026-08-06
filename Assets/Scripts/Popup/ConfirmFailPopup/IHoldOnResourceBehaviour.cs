namespace MNV
{
    public interface IHoldOnResourceBehaviour
    {
        void OnShow();
        void OnSetup(bool willShow);
        bool ShouldShow();
        int GetQuantity();
    }
}
