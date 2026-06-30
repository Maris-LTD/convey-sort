using System;
using System.Collections.Generic;

namespace BallSort.UserSegment
{
    public class EngagementDimension : ISegmentDimension
    {
        private const string Prefix = "E_";
        
        private const string Newbie = Prefix + "Newbie";
        private const string Casual = Prefix + "Casual";
        private const string ActiveLoyal = Prefix + "Active Loyal";
        private const string HardCore = Prefix + "Hard Core";
        private const string Comeback = Prefix + "Comeback";
        private const string ChurnRisk = Prefix + "Churn Risk";
        private const string Unknown = Prefix + "Unknown";

        private readonly Thresholds _t;

        public EngagementDimension(ISegmentConfig config)
        {
            _t = new Thresholds(config);
        }

        public string Resolve(SegmentTrackingData data)
        {
            if (data.sessionTotal < _t.newbieSession)
                return Newbie;

            var now = DateTime.UtcNow;

            if (IsComeback(data, now))
                return Comeback;

            if (IsChurnRisk(data))
                return ChurnRisk;

            double spd = SessionPerDay(data);

            if (spd > _t.hardcoreSpd)
                return HardCore;

            if (spd >= _t.loyalSpd)
                return PercentDayLogin(data, now) > _t.loyalLoginPercent ? ActiveLoyal : Unknown;

            return Casual;
        }

        private bool IsComeback(SegmentTrackingData data, DateTime now)
        {
            if (data.loginDays.Count < 2)
                return false;

            var install = new DateTime(data.installDayTicks);
            var lastLogin = install.AddDays(data.loginDays[data.loginDays.Count - 2]);
            return (now.Date - lastLogin.Date).Days > _t.comebackGapDays;
        }

        private bool IsChurnRisk(SegmentTrackingData data)
        {
            int n = data.loginDays.Count;
            if (n < 3)
                return false;

            double session2 = (data.sessionsByDays[n - 2] + data.sessionsByDays[n - 3]) / 2d;
            double play2 = (data.playTimes[n - 2] + data.playTimes[n - 3]) / 2d;

            double avgSession = AverageExceptToday(data.sessionsByDays);
            double avgPlay = AverageExceptToday(data.playTimes);

            return session2 < _t.churnRatio * avgSession || play2 < _t.churnRatio * avgPlay;
        }

        private static double SessionPerDay(SegmentTrackingData data)
        {
            if (data.dayTotal <= 0)
                return 0d;

            return (double)data.sessionTotal / data.dayTotal;
        }

        private static double PercentDayLogin(SegmentTrackingData data, DateTime now)
        {
            var install = new DateTime(data.installDayTicks);
            int daysSinceInstall = (now.Date - install.Date).Days;
            if (daysSinceInstall <= 0)
                return 1d;

            return (double)data.loginDays.Count / daysSinceInstall;
        }

        private static double AverageExceptToday(List<int> values)
        {
            int count = values.Count - 1;
            if (count <= 0)
                return 0d;

            long sum = 0;
            for (int i = 0; i < count; i++)
                sum += values[i];

            return (double)sum / count;
        }

        private static double AverageExceptToday(List<long> values)
        {
            int count = values.Count - 1;
            if (count <= 0)
                return 0d;

            long sum = 0;
            for (int i = 0; i < count; i++)
                sum += values[i];

            return (double)sum / count;
        }

        private readonly struct Thresholds
        {
            public readonly float newbieSession;
            public readonly float comebackGapDays;
            public readonly float churnRatio;
            public readonly float loyalLoginPercent;
            public readonly float hardcoreSpd;
            public readonly float loyalSpd;

            public Thresholds(ISegmentConfig c)
            {
                newbieSession = c.Get("engagement.newbieSession", 4f);
                comebackGapDays = c.Get("engagement.comebackGapDays", 5f);
                churnRatio = c.Get("engagement.churnRatio", 0.6f);
                loyalLoginPercent = c.Get("engagement.loyalLoginPercent", 0.7f);
                hardcoreSpd = c.Get("engagement.hardcoreSpd", 4f);
                loyalSpd = c.Get("engagement.loyalSpd", 1.5f);
            }
        }
    }
}
