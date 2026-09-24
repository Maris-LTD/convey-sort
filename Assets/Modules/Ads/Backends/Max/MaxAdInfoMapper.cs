namespace Games.Modules.Ads.Max
{
    public static class MaxAdInfoMapper
    {
        private const string MediationSource = "applovin_max_sdk";

        public static AdEventInfo ToEventInfo(AdFormatKind format, MaxSdkBase.AdInfo info)
        {
            if (info == null)
                return new AdEventInfo(format, MediationSource, null, null, null, 0, null, null, null);

            return new AdEventInfo(
                format,
                MediationSource,
                info.AdUnitIdentifier,
                info.NetworkName,
                info.Placement,
                info.Revenue,
                info.RevenuePrecision,
                info.WaterfallInfo != null ? info.WaterfallInfo.Name : null,
                info.CreativeIdentifier);
        }

        public static AdDisplayError ToDisplayError(MaxSdkBase.ErrorInfo error)
        {
            if (error == null)
                return AdDisplayError.Unknown;

            return error.Code switch
            {
                MaxSdkBase.ErrorCode.NoFill => AdDisplayError.NoFill,
                MaxSdkBase.ErrorCode.NetworkError => AdDisplayError.Network,
                MaxSdkBase.ErrorCode.NetworkTimeout => AdDisplayError.Timeout,
                _ => AdDisplayError.Unknown,
            };
        }

        public static AdsInitResult ToInitResult(MaxSdkBase.SdkConfiguration config)
        {
            string geography = config.ConsentFlowUserGeography.ToString();

            // SdkConfiguration.AppTrackingStatus chỉ tồn tại khi target iOS (MaxSdkBase.cs:182).
#if UNITY_IOS
            // Unavailable = iOS < 14: không có gì để hỏi, vẫn tính là xong.
            bool trackingResolved = config.AppTrackingStatus != MaxSdkBase.AppTrackingStatus.NotDetermined;
            string trackingStatus = config.AppTrackingStatus.ToString();
#else
            bool trackingResolved = true;
            string trackingStatus = "N/A";
#endif

            return new AdsInitResult(true, trackingResolved, geography, trackingStatus);
        }
    }
}
