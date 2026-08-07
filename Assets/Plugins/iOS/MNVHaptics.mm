#import <UIKit/UIKit.h>

static UISelectionFeedbackGenerator *g_selection = nil;
static UIImpactFeedbackGenerator *g_light = nil;
static UIImpactFeedbackGenerator *g_medium = nil;
static UIImpactFeedbackGenerator *g_heavy = nil;
static UINotificationFeedbackGenerator *g_notification = nil;

static bool MNVHapticAvailable()
{
    if (@available(iOS 10.0, *)) return true;
    return false;
}

static void MNVHapticEnsureInit()
{
    if (@available(iOS 10.0, *))
    {
        if (g_selection == nil)
        {
            g_selection = [[UISelectionFeedbackGenerator alloc] init];
            g_light = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
            g_medium = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
            g_heavy = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleHeavy];
            g_notification = [[UINotificationFeedbackGenerator alloc] init];
        }
    }
}

extern "C"
{
    bool _mnvHapticSupported()
    {
        return MNVHapticAvailable();
    }

    void _mnvHapticPlay(int nativeType)
    {
        if (!MNVHapticAvailable()) return;

        if (@available(iOS 10.0, *))
        {
            MNVHapticEnsureInit();

            switch (nativeType)
            {
                case 0:
                    [g_selection prepare];
                    [g_selection selectionChanged];
                    break;
                case 1:
                    [g_light prepare];
                    [g_light impactOccurred];
                    break;
                case 2:
                    [g_medium prepare];
                    [g_medium impactOccurred];
                    break;
                case 3:
                    [g_heavy prepare];
                    [g_heavy impactOccurred];
                    break;
                case 4:
                    [g_notification prepare];
                    [g_notification notificationOccurred:UINotificationFeedbackTypeSuccess];
                    break;
                case 5:
                    [g_notification prepare];
                    [g_notification notificationOccurred:UINotificationFeedbackTypeWarning];
                    break;
                case 6:
                    [g_notification prepare];
                    [g_notification notificationOccurred:UINotificationFeedbackTypeError];
                    break;
                default:
                    [g_medium prepare];
                    [g_medium impactOccurred];
                    break;
            }
        }
    }
}
