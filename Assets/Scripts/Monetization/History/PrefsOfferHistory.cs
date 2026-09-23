using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace MNV.Monetization
{
    public class PrefsOfferHistory : IOfferHistory
    {
        public const string ModuleId = "offerhistory";
        private const string SaveKey = "iap_offer_history";

        private readonly OfferHistorySaveData _data;
        private readonly Dictionary<string, OfferRecord> _byId = new();

        public PrefsOfferHistory()
        {
            _data = Load();

            if (string.IsNullOrEmpty(_data.installDateUtc))
            {
                _data.installDateUtc = ToIso(DateTime.UtcNow);
                Save();
            }

            foreach (var record in _data.records)
                _byId[record.offerId] = record;
        }

        public DateTime InstallDateUtc => Parse(_data.installDateUtc);

        public int GetShownCount(string offerId) =>
            _byId.TryGetValue(offerId, out var r) ? r.shownCount : 0;

        public DateTime GetLastShownUtc(string offerId) =>
            _byId.TryGetValue(offerId, out var r) ? Parse(r.lastShownUtc) : default;

        public bool IsPurchased(string offerId) =>
            _byId.TryGetValue(offerId, out var r) && r.purchased;

        public void MarkShown(string offerId)
        {
            var record = GetOrCreate(offerId);
            record.shownCount++;
            record.lastShownUtc = ToIso(DateTime.UtcNow);
            Save();
        }

        public void MarkPurchased(string offerId)
        {
            var record = GetOrCreate(offerId);
            record.purchased = true;
            Save();
        }

        private OfferRecord GetOrCreate(string offerId)
        {
            if (_byId.TryGetValue(offerId, out var record))
                return record;

            record = new OfferRecord { offerId = offerId };
            _byId[offerId] = record;
            _data.records.Add(record);
            return record;
        }

        private void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(_data));
            PlayerPrefs.Save();
        }

        private static OfferHistorySaveData Load()
        {
            var json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json))
                return new OfferHistorySaveData();

            try
            {
                return JsonUtility.FromJson<OfferHistorySaveData>(json) ?? new OfferHistorySaveData();
            }
            catch
            {
                return new OfferHistorySaveData();
            }
        }

        private static string ToIso(DateTime value) =>
            value.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);

        private static DateTime Parse(string value)
        {
            if (string.IsNullOrEmpty(value))
                return default;

            return DateTime.TryParse(value, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var result)
                ? result
                : default;
        }

        [Serializable]
        private class OfferHistorySaveData
        {
            public string installDateUtc;
            public List<OfferRecord> records = new();
        }

        [Serializable]
        private class OfferRecord
        {
            public string offerId;
            public int shownCount;
            public string lastShownUtc;
            public bool purchased;
        }
    }
}
