using System;
using System.Collections.Generic;
using BallSort.Adapter;

namespace BallSort.Gameplay.Background 
{
    using UnityEngine;

    public class InGameBackgroundController : MonoBehaviour
    {
        [SerializeField]  private  List<GameObject> backgroundList = new();

        public void Start()
        {
            var bgConfig = GameConfigAdapter.BackgroundImage;
            backgroundList.ForEach(x => x.SetActive(false));

            if (bgConfig < backgroundList.Count)
            {
                backgroundList[bgConfig].SetActive(true);
            }
            else
            {
                backgroundList[0].SetActive(true);
            }
        }
    }
}