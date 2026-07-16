using System;

namespace MNV.Monetization
{
    [Serializable]
    public struct DayIntervalEntry
    {
        public int dayFrom;
        public float intervalSeconds; // < 0 => chỉ show lần đầu tiên (first entry)
    }
}
