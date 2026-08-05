using UnityEngine;
using Facebook.Unity;

public class FBSdk : MonoBehaviour
{
    [SerializeField] private bool isLog = true;

    private void Awake()
    {
        Debug.LogError("FBSdk Awake");
        DontDestroyOnLoad(gameObject);
        InitFacebook();
    }

    private void InitFacebook()
    {
        if (FB.IsInitialized)
        {
            if (isLog) Debug.Log("[FB] Already initialized");
            FB.ActivateApp();
            return;
        }

        if (isLog) Debug.Log("[FB] Init...");
        FB.Init(OnFacebookInitComplete);
    }

    private void OnFacebookInitComplete()
    {
        if (!FB.IsInitialized)
        {
            Debug.Log("[FB] Init callback but still not initialized");
            return;
        }

        if (isLog) Debug.Log("[FB] Init OK");
        FB.ActivateApp(); 
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus && FB.IsInitialized)
        {
            FB.ActivateApp();
        }
    }
}
