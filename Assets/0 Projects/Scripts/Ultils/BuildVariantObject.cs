using System;
using BallSort.Global;
using UnityEngine;

namespace BallSort.Utils
{
    [Flags]
    public enum BuildVariantMask
    {
        None = 0,
        Product = 1 << 0,
        QA = 1 << 1,
        Marketing = 1 << 2,
    }

    public static class BuildVariantMaskExtensions
    {
        public static bool MatchesCurrentVariant(this BuildVariantMask mask)
        {
            return (mask & CurrentMask()) != 0;
        }

        private static BuildVariantMask CurrentMask()
        {
            switch (AppBuildVariant.Current)
            {
                case BuildVariant.Marketing: return BuildVariantMask.Marketing;
                case BuildVariant.QA: return BuildVariantMask.QA;
                default: return BuildVariantMask.Product;
            }
        }
    }

    public class BuildVariantObject : MonoBehaviour
    {
        [SerializeField] private BuildVariantMask activeIn = BuildVariantMask.QA | BuildVariantMask.Marketing;

        private void Awake()
        {
            if (!activeIn.MatchesCurrentVariant())
            {
                gameObject.SetActive(false);
            }
        }
    }
}
