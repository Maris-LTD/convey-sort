using System;
using UnityEngine;

namespace BallSort.UserSegment
{
    public class SegmentTrackingStore : ISegmentTrackingStore
    {
        private static readonly string SaveKey = "SEGMENT_TRACKING_" + Application.identifier;

        private SegmentTrackingData _data;

        public SegmentTrackingData Data
        {
            get
            {
                if (_data == null)
                    Load();
                return _data;
            }
        }

        public event Action Changed;

        public void Load()
        {
            if (PlayerPrefs.HasKey(SaveKey))
                _data = JsonUtility.FromJson<SegmentTrackingData>(PlayerPrefs.GetString(SaveKey));

            if (_data == null)
            {
                _data = new SegmentTrackingData();
                Save();
            }
        }

        public void MarkChanged()
        {
            Save();
            Changed?.Invoke();
        }

        private void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(_data));
            PlayerPrefs.Save();
        }
    }
}
