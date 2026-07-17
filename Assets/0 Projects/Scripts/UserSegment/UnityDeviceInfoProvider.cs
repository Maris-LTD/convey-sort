using System;
using System.Globalization;
using UnityEngine;

namespace BallSort.UserSegment
{
    public class UnityDeviceInfoProvider : IDeviceInfoProvider
    {
        public RuntimePlatform Platform
        {
            get
            {
#if UNITY_EDITOR && UNITY_ANDROID
                return RuntimePlatform.Android;
#elif UNITY_EDITOR && UNITY_IOS
                return RuntimePlatform.IPhonePlayer;
#else
                return Application.platform;
#endif
            }
        }

        public string CountryCode
        {
            get
            {
                try
                {
                    return RegionInfo.CurrentRegion.TwoLetterISORegionName;
                }
                catch (Exception)
                {
                    return string.Empty;
                }
            }
        }
    }
}
