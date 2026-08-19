using Amobear.Core;

public static class AmoreCoreEvents
{
    private static bool _firebaseSignalSent;
    private static bool _remoteConfigSignalSent;

    public static void FirebaseAvailable()
    {
        if (_firebaseSignalSent) return;
        _firebaseSignalSent = true;
        Server.Get<OnFirebaseAvailable>().Dispatch();
    }

    public static void FirebaseInitFail()
    {
        if (_firebaseSignalSent) return;
        _firebaseSignalSent = true;
        Server.Get<OnFirebaseInitFail>().Dispatch();
    }

    public static void RemoteConfigComplete()
    {
        if (_remoteConfigSignalSent) return;
        _remoteConfigSignalSent = true;
        Server.Get<OnFetchRemoteConfigComplete>().Dispatch();
    }

    public static void GameLoadingFromHome()
    {
        Server.Get<OnGameLoadingFromHome>().Dispatch();
    }
}
