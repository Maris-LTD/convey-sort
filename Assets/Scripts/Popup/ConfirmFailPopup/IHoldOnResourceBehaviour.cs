namespace MNV
{
    public interface IHoldOnResourceBehaviour
    {
        void OnShow();
        void OnSetup(bool willShow);
        bool ShouldShow();
        string GetQuantityText();
    }
}
