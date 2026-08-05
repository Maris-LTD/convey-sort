using AdjustSdk;
using Firebase.Analytics;
using Io.AppMetrica;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Amobear.Core;

public class SegmentCamp : SingletonMono<SegmentCamp>
{
    public bool IsSegmentTest = false;
    private const string adjustCampaignKey = "adjustCampaignKey";
    private const string remoteIAPCampPrf = "remoteIAPCampKey";

    public static string RemoteCampaign
    {
        get => PlayerPrefs.GetString(remoteIAPCampPrf);
        set => PlayerPrefs.SetString(remoteIAPCampPrf, value);
    }

    public static string AdjustCampaign { get => PlayerPrefs.GetString(adjustCampaignKey); set => PlayerPrefs.SetString(adjustCampaignKey, value); }

    public void GetUserCampaign(AdjustConfig adjustConfig)
    {
        adjustConfig.AttributionChangedDelegate += delegate (AdjustAttribution attribution)
        {
            Debug.Log("GetUserCampaign");
            if (attribution == null)
            {
                return;
            }
            if (AdjustCampaign == "")
            {
                if (!string.IsNullOrEmpty(attribution.TrackerName))
                {
                    Debug.Log("Tracker Name: " + attribution.TrackerName);
                    if (attribution.TrackerName.ToLower().Equals("organic"))
                    {
                        AdjustCampaign = "organic";
                    }
                    else
                    {
                        AdjustCampaign = attribution.Campaign.ToLower().Trim();
                    }
                }
                else
                {
                    AdjustCampaign = "organic";
                }
                Debug.Log("Campaign: " + AdjustCampaign);
            }
            AppMetrica.ReportExternalAttribution(ExternalAttributions.Adjust(attribution));
            FirebaseAnalytics.LogEvent("from_campaign", "name", AdjustCampaign);


            this.Wait(0.5f, () =>
            {
                if (IsSegmentTest)
                {
                    AdjustCampaign = "google";
                    Debug.Log("IAPUser " + IAPUser);
                }
            });
        };
    }

    public static bool IAPUser
    {
        get
        {
            try
            {
                string iapCampString = "";

                if (FirebaseManager.Instance)
                {
                    iapCampString = FirebaseManager.Instance.IAPCampaignName;
                }

                if (!string.IsNullOrEmpty(iapCampString))
                {
                    RemoteCampaign = iapCampString;
                }

                RemoteCampaign = RemoteCampaign.ToLower();
                string[] campaigns = RemoteCampaign.Split(',');
                bool b = false;
                if (AdjustCampaign != "")
                {
                    foreach (string camp in campaigns)
                    {
                        Debug.Log(camp + "-" + AdjustCampaign);
                        if (string.Equals(camp.Trim(), AdjustCampaign))
                        {
                            b = true;
                            break;
                        }
                    }
                }

                return b;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }
    }

}
