using System;
using UnityEngine;

namespace BallSort.Gameplay
{
    public abstract class ABaseBooster
    {
        protected IBoosterContext Ctx { get; private set;}

        public abstract BoosterType BoosterType { get; }
        public abstract BoosterTargetKind TargetKind { get; }

        public void Initialize(IBoosterContext ctx)
        {
            Ctx = ctx;
            OnInitialize();
        }

        protected virtual void OnInitialize(){}

        public virtual void OnEnterPreUse(){}
        public virtual void OnExitPreUse(){}
        public virtual bool IsValidTarget(in BoosterTarget t) => true;
        public abstract BoosterResult Apply(in BoosterTarget t, Action onComplete);
    }

    public struct BoosterResult
    {
        public readonly bool success;
        public readonly string failMessage;
        public static BoosterResult Ok => new(true, null);
        public static BoosterResult Fail(string toast) => new (false, toast);
        
        BoosterResult(bool success, string failMessage)
        {
            this.success = success;
            this.failMessage = failMessage;
        }
    }

    public struct BoosterTarget
    {
        public readonly object target;
        public readonly RectTransform sourceRect;
        public static BoosterTarget None => default;

        public BoosterTarget(object target, RectTransform sourceRect = null)
        {
            this.target = target;
            this.sourceRect = sourceRect;
        }
    }
}