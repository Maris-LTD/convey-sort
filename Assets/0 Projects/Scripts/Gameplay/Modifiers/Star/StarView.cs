using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class StarView : MonoBehaviour
    {
        [SerializeField] private List<Transform> slots;

        public List<Transform> Slots => slots;
    }
}
