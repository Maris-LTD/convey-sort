using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

/// <summary>
/// Fixes two known iOS build problems that appear when the Yandex AppLovin adapter
/// is used together with the AppMetrica Unity plugin on Unity 6000.3.x:
///
///   Problem 1 (CocoaPods version conflict)
///     The AppMetrica Unity plugin (latest 6.9.0) pins AppMetricaAnalytics /
///     AppMetricaLibraryAdapter at 6.2.0, but YandexMobileAds 8.1.0 (adapter
///     8.1.0.1) requires AppMetricaLibraryAdapter ~> 6.3.0. `pod install` fails with
///     "could not find compatible versions for pod AppMetricaLibraryAdapter".
///     Fix: bump the AppMetrica pods in the generated Podfile to 6.3.0.
///
///   Problem 2 (linker error on Unity 6000.3.0f1+)
///     From Unity 6000.3.0f1+, the exported Xcode project no longer sets
///     BUILD_LIBRARY_FOR_DISTRIBUTION = NO on the CocoaPods targets, which breaks
///     AppMetricaLibraryAdapter linking ("Undefined symbols ... AppMetricaLibraryAdapter").
///     Fix: re-add the setting via a Podfile post_install hook.
///     Ref: github.com/cleveradssolutions/CAS-Unity/issues/19
///
/// EDM4U generates the Podfile at PostProcessBuild order 40 and runs `pod install`
/// at order 50, so this script runs at 45 — after the Podfile exists, before install.
/// This keeps everything inside the throwaway Xcode export: no PackageCache edits,
/// no embedded package, and it re-applies automatically on every build.
/// </summary>
public static class AppMetricaYandexBuildFixer
{
    // Runs between EDM4U's Podfile generation (40) and `pod install` (50).
    private const int kCallbackOrder = 45;

    // Must match what the installed Yandex adapter requires. If you upgrade the
    // Yandex adapter, update this to the AppMetrica version it pulls (its YandexMobileAds
    // dependency, e.g. `~> 6.3.0`).
    private const string kAppMetricaVersion = "6.3.0";

    // CocoaPods targets that must build with BUILD_LIBRARY_FOR_DISTRIBUTION = NO.
    private static readonly string[] kDistributionNoTargets = { "AppMetricaLibraryAdapter" };

    private const string kHookMarker = "# AppMetrica/Yandex BUILD_LIBRARY_FOR_DISTRIBUTION fix (auto-generated)";

    [PostProcessBuild(kCallbackOrder)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS)
            return;

        string podfilePath = Path.Combine(pathToBuiltProject, "Podfile");
        if (!File.Exists(podfilePath))
        {
            Debug.LogWarning($"[AppMetricaYandexBuildFixer] Podfile not found at '{podfilePath}'; skipping.");
            return;
        }

        string podfile = File.ReadAllText(podfilePath);
        string original = podfile;

        // --- Fix 1: align AppMetrica pod versions with the Yandex requirement ---
        podfile = SetPodVersion(podfile, "AppMetricaAnalytics", kAppMetricaVersion);
        podfile = SetPodVersion(podfile, "AppMetricaLibraryAdapter", kAppMetricaVersion);

        // --- Fix 2: re-add BUILD_LIBRARY_FOR_DISTRIBUTION = NO via post_install ---
        if (!podfile.Contains(kHookMarker))
        {
            if (Regex.IsMatch(podfile, @"(?m)^\s*post_install\b"))
            {
                Debug.LogWarning(
                    "[AppMetricaYandexBuildFixer] An existing post_install hook was found in the Podfile. " +
                    "Skipping auto-injection to avoid a duplicate hook (CocoaPods allows only one). " +
                    "Add BUILD_LIBRARY_FOR_DISTRIBUTION = 'NO' for AppMetricaLibraryAdapter into that hook manually.");
            }
            else
            {
                podfile += BuildPostInstallHook();
            }
        }

        if (podfile != original)
        {
            File.WriteAllText(podfilePath, podfile);
            Debug.Log($"[AppMetricaYandexBuildFixer] Patched Podfile: AppMetrica pods -> {kAppMetricaVersion}, " +
                      "BUILD_LIBRARY_FOR_DISTRIBUTION post_install hook added.");
        }
    }

    // Rewrites `pod '<name>', '<anything>'` to use the target version.
    private static string SetPodVersion(string podfile, string podName, string version)
    {
        string pattern = @"pod\s+'" + Regex.Escape(podName) + @"'\s*,\s*'[^']*'";
        string replacement = $"pod '{podName}', '{version}'";
        return Regex.Replace(podfile, pattern, replacement);
    }

    private static string BuildPostInstallHook()
    {
        string list = string.Join(", ", System.Array.ConvertAll(kDistributionNoTargets, t => $"'{t}'"));
        return "\n" + kHookMarker + "\n" +
               "post_install do |installer|\n" +
               $"  distribution_no_targets = [{list}]\n" +
               "  installer.pods_project.targets.each do |t|\n" +
               "    next unless distribution_no_targets.include?(t.name)\n" +
               "    t.build_configurations.each do |c|\n" +
               "      c.build_settings['BUILD_LIBRARY_FOR_DISTRIBUTION'] = 'NO'\n" +
               "    end\n" +
               "  end\n" +
               "end\n";
    }
}
