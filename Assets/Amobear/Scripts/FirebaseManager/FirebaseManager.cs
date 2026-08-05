using ColorAMBPuzzle;
using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
using Firebase.RemoteConfig;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Amobear.Core;


public class FirebaseManager : SingletonMono<FirebaseManager>
{
    [HideInInspector] public string IAPCampaignName;

    public int TimeInterAfterIAP;

    private void Awake()
    {
        Init();
    }

    public void Init()
    {
        OnInit();
    }

    void OnInit()
    {
        try
        {
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                var dependencyStatus = task.Result;
                if (dependencyStatus == Firebase.DependencyStatus.Available)
                {
                    Debug.Log("CheckAndFixDependenciesAsync success!");
                    FetchRemoteConfig();
                    Server.Get<OnFirebaseAvailable>().Dispatch();
                }
                else
                {
                    Server.Get<OnFirebaseInitFail>().Dispatch();
                    UnityEngine.Debug.LogError(System.String.Format(
                        "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
                }
            });
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            Server.Get<OnFirebaseInitFail>().Dispatch();
        }
    }

    async void FetchRemoteConfig()
    {
        IAPCampaignName = SegmentCamp.RemoteCampaign;

        try
        {
            await FirebaseRemoteConfig.DefaultInstance.FetchAsync(new System.TimeSpan(0));
            Debug.Log("Log::: Fetch Remote Config: Completed........");

            await FirebaseRemoteConfig.DefaultInstance.ActivateAsync();
            Debug.Log("Log::: Activate Remote Config: Completed........");
        }
        catch (System.Exception e)
        {
            Debug.Log("Log::: Remote Config Failed: " + e);
        }

        RefrectProperties();
    }


    private void RefrectProperties()
    {
        TimeInterAfterIAP = (int)FirebaseRemoteConfig.DefaultInstance.GetValue("timeInterIntervalAfterIAP").LongValue;

        #region Other Configs

        // IAP Campaign Name
        string iAPCampaign = FirebaseRemoteConfig.DefaultInstance.GetValue("iap_campagin_name").StringValue;
        if (SegmentCamp.Instance.IsSegmentTest)
        {
            iAPCampaign = FirebaseRemoteConfig.DefaultInstance.GetValue("iap_campagin_name_test").StringValue;
        }

        if (iAPCampaign != "" && !string.IsNullOrEmpty(iAPCampaign))
        {
            IAPCampaignName = iAPCampaign;
        }

        AdsManager.Instance.IsMultiAdsID = FirebaseRemoteConfig.DefaultInstance.GetValue("IsMultiAdsID").BooleanValue;
        IAPManager.Instance.XsollaActive = FirebaseRemoteConfig.DefaultInstance.GetValue("XsollaActive").BooleanValue;

        var adTrackingVal = FirebaseRemoteConfig.DefaultInstance.GetValue("enable_ad_load_tracking");
        if (adTrackingVal.Source != Firebase.RemoteConfig.ValueSource.StaticValue)
            AdsManager.Instance.EnableAdLoadTracking = adTrackingVal.BooleanValue;

        #endregion

        Server.Get<OnFetchRemoteConfigComplete>().Dispatch();
    }
}
