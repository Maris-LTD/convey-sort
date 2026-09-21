using System.Collections.Generic;

namespace BallSort.Gameplay.Services
{
    public class GuaranteedWinEvaluator
    {
        private readonly SameColorHolderPreference _sameColorPreference = new();

        public bool IsGuaranteedWin(IHolderService holderService)
        {
            if (holderService == null) return false;

            var holders = holderService.Holders;
            if (holders == null) return false;

            if (!TryGetSoleUnfinishedHolder(holders, out Holder unfinished)) return false;

            var moversOnSplines = holderService.GetMoversOnSplines();
            if (moversOnSplines == null || moversOnSplines.Count == 0) return false;
            if (!ShareOneColor(moversOnSplines)) return false;

            Holder destination = FindSoleDestination(holders, moversOnSplines);
            if (destination == null) return false;
            if (unfinished != null && unfinished != destination) return false;

            return CountFreeSlots(destination) == moversOnSplines.Count;
        }

        private bool ShareOneColor(IReadOnlyList<Mover> movers)
        {
            int colorId = -1;

            foreach (var mover in movers)
            {
                if (mover == null) return false;
                if (colorId == -1) colorId = mover.ColorMatchId;
                else if (mover.ColorMatchId != colorId) return false;
            }

            return colorId != -1;
        }

        private bool TryGetSoleUnfinishedHolder(IReadOnlyList<Holder> holders, out Holder unfinished)
        {
            unfinished = null;

            foreach (var holder in holders)
            {
                if (holder == null) continue;
                if (holder.IsReceiving) return false;
                if (holder.IsCompleted || holder.IsEmpty) continue;

                if (unfinished != null) return false;
                if (!holder.IsSingleColor) return false;

                unfinished = holder;
            }

            return true;
        }

        private Holder FindSoleDestination(IReadOnlyList<Holder> holders, IReadOnlyList<Mover> moversOnSplines)
        {
            Holder destination = null;

            foreach (var holder in holders)
            {
                if (holder == null || holder.IsCompleted || holder.IsContinue) continue;
                if (!CanReceiveAll(holder, moversOnSplines)) continue;
                if (DefersAll(holder, moversOnSplines, holders)) continue;

                if (destination != null) return null;
                destination = holder;
            }

            return destination;
        }

        private bool DefersAll(Holder holder, IReadOnlyList<Mover> movers, IReadOnlyList<Holder> holders)
        {
            foreach (var mover in movers)
            {
                if (mover == null) continue;
                if (!_sameColorPreference.ShouldDefer(holder, mover, holders)) return false;
            }

            return true;
        }

        private bool CanReceiveAll(Holder holder, IReadOnlyList<Mover> movers)
        {
            foreach (var mover in movers)
            {
                if (mover == null) continue;

                var longMod = LongMoverReception.GetModifier(mover);
                if (longMod != null && !longMod.IsLeader) continue;

                if (!holder.CanReceiveMoverByLogic(mover, out _)) return false;
            }

            return true;
        }

        private int CountFreeSlots(Holder holder)
        {
            int free = 0;
            var movers = holder.Movers;

            for (int i = 0; i < movers.Count; i++)
            {
                if (movers[i] == null) free++;
            }

            return free;
        }
    }
}
