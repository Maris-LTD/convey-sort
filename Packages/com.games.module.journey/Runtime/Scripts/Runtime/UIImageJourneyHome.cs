using Electron.Eject;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Journey
{
    public class UIImageJourneyHome : MonoBehaviour
    {
        [SerializeField] private Image _image;
        
        [Inject] private readonly IJourneyController _journeyController;

        private void Start()
        {
            ChangeImage();
        }

        private void OnEnable()
        {
            JourneyController.OnImageChange += ChangeImage;
        }

        private void OnDisable()
        {
            JourneyController.OnImageChange -= ChangeImage;
        }

        private void ChangeImage()
        {
            _image.sprite = _journeyController.Image;
        }
    }
}