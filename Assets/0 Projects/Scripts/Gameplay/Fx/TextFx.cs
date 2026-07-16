using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BallSort.Gameplay
{
    public class TextFx : MonoBehaviour
    {
        [SerializeField] private List<GameObject> texts;

        private void OnEnable()
        {
            var rand = Random.Range(0, texts.Count);
            texts.ForEach(text => text.SetActive(false));
            texts[rand].SetActive(true);
        }
    }
}