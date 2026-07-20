using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class StarView : MonoBehaviour
    {
        [SerializeField] private List<Transform> slots;
        [SerializeField] private Animator animator;
        
        public Animator Animator => animator;
        public List<Transform> Slots => slots;
    }
}
