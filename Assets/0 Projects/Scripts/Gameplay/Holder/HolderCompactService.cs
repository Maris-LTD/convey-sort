using System;
using System.Collections.Generic;
using DG.Tweening;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class HolderCompactService
    {
        [Inject] private readonly ILongMoverManager _longMoverManager;

        private readonly List<Mover> _chainBuffer = new();

        public bool NeedsCompaction(Holder holder)
        {
            if (holder == null) return false;

            var movers = holder.Movers;
            bool seenMover = false;
            for (int i = 0; i < movers.Count; i++)
            {
                if (movers[i] != null)
                {
                    seenMover = true;
                    continue;
                }

                if (seenMover) return true;
            }

            return false;
        }

        public bool Compact(Holder holder, Action onComplete = null)
        {
            if (!NeedsCompaction(holder))
            {
                onComplete?.Invoke();
                return false;
            }

            var movers = holder.Movers;
            int width = holder.Width > 0 ? holder.Width : 1;
            var packed = new Mover[movers.Count];

            // Cặp Long còn ở ngoài cần hai ô trống thẳng cột. Xếp xen kẽ theo thứ tự mặc định có thể để ball
            // lẻ ăn mỗi cột một ô rồi bịt hết chỗ của cặp đó, nên khi có cặp đang chờ thì dồn khối cứng
            // (chained/long) xuống trước, ball lẻ xếp sau và phải chừa cột lại.
            int pendingPairs = CountPendingPairs(holder);
            bool rigidFirst = pendingPairs > 0;

            for (int pass = rigidFirst ? 0 : 1; pass <= 1; pass++)
            {
                for (int i = movers.Count - 1; i >= 0; i--)
                {
                    var mover = movers[i];
                    if (mover == null) continue;
                    if (Array.IndexOf(packed, mover) >= 0) continue;

                    // Cụm Chained còn dây phải rơi nguyên khối và đúng căn hàng, nếu không khung xích sẽ vắt
                    // qua hai hàng lệch nhau.
                    var chainBlock = ChainedCompact.GetLiveBlock(mover, movers, width, _chainBuffer);
                    var group = chainBlock == null ? LongMoverReception.GetModifier(mover)?.Group : null;
                    var partner = group?.Other(mover);
                    bool isPair = partner != null && movers.Contains(partner);

                    if (rigidFirst && (chainBlock != null || isPair) != (pass == 0)) continue;

                    bool placed;
                    if (chainBlock != null)
                    {
                        placed = ChainedCompact.TryPlaceBlock(packed, width, chainBlock);
                    }
                    else
                    {
                        placed = isPair
                            ? TryPlacePair(packed, width, group.Leader, group.Follower)
                            : TryPlaceSingle(packed, width, mover, pendingPairs);
                    }

                    // Bail out without touching the live layout so a half-placed pair/cụm can never be committed.
                    if (!placed)
                    {
                        onComplete?.Invoke();
                        return false;
                    }
                }
            }

            for (int i = 0; i < movers.Count; i++)
            {
                movers[i] = packed[i];
            }

            holder.UpdateClickableMovers();
            holder.RequestCompact(onComplete);
            return true;
        }

        public void CompactAll(IReadOnlyList<Holder> holders, float stagger, Action onComplete = null)
        {
            if (holders == null)
            {
                onComplete?.Invoke();
                return;
            }

            int pending = 0;
            bool dispatched = false;
            float delay = 0f;

            void OnHolderDone()
            {
                pending--;
                if (dispatched && pending <= 0) onComplete?.Invoke();
            }

            for (int i = 0; i < holders.Count; i++)
            {
                var holder = holders[i];
                if (!NeedsCompaction(holder)) continue;

                pending++;
                DOVirtual.DelayedCall(delay, () => Compact(holder, OnHolderDone));
                delay += stagger;
            }

            dispatched = true;
            if (pending <= 0) onComplete?.Invoke();
        }

        private bool TryPlacePair(Mover[] packed, int width, Mover leader, Mover follower)
        {
            if (leader == null || follower == null) return false;
            if (!LongMoverReception.TryGetLeaderFrontSlot(packed, width, out int frontSlot)) return false;

            packed[frontSlot] = leader;
            packed[frontSlot + width] = follower;
            return true;
        }

        private bool TryPlaceSingle(Mover[] packed, int width, Mover mover, int pendingPairs)
        {
            if (pendingPairs > 0 &&
                LongMoverReception.TryGetPairSafeSlot(packed, width, pendingPairs, out int safeSlot))
            {
                packed[safeSlot] = mover;
                return true;
            }

            for (int i = packed.Length - 1; i >= 0; i--)
            {
                if (packed[i] != null) continue;

                packed[i] = mover;
                return true;
            }

            return false;
        }

        private int CountPendingPairs(Holder holder)
        {
            if (_longMoverManager == null) return 0;

            var movers = holder.Movers;
            for (int i = 0; i < movers.Count; i++)
            {
                if (movers[i] == null) continue;

                return _longMoverManager.CountPendingPairs(movers[i].ColorMatchId, holder);
            }

            return 0;
        }
    }
}
