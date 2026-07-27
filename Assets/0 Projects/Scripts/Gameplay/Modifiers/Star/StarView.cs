using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class StarView : MonoBehaviour
    {
        [SerializeField] private List<Transform> slots;
        [SerializeField] private Animator animator;
        [SerializeField] private BoxCollider2D boxCollider2D;
        
        public Animator Animator => animator;
        public List<Transform> Slots => slots;
        public BoxCollider2D BoxCollider2D => boxCollider2D;
    }
}
