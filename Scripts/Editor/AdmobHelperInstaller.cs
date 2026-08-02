using System;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;

namespace AdmobHelper.EditorTools
{
    public enum InstallStatus
    {
        NotInstalled,
        Installing,
        Installed,
        InstallFailed
    }

    public static class AdmobHelperInstaller
    {
        private const string PackageName = "com.google.ads.mobile";
        private const string DefineSymbol = "ADMOBHELPER_INSTALLED";
        private static readonly string[] RegistryScopes = { "com.google.ads.mobile", "com.google.external-dependency-manager" };

        private static AddRequest activeAddRequest;
        private static Action<bool, string> activeCallback;

        public static InstallStatus GetStatus()
        {
            if (HasDefineSymbol(BuildTargetGroup.Standalone) || HasDefineSymbol(GetActiveMobileGroup()))
                return InstallStatus.Installed;

            var raw = EditorPrefs.GetString(PrefKey(), InstallStatus.NotInstalled.ToString());
            return Enum.TryParse(raw, out InstallStatus s) ? s : InstallStatus.NotInstalled;
        }

        public static void Install(Action<bool, string> onComplete)
        {
            EditorPrefs.SetString(PrefKey(), InstallStatus.Installing.ToString());
            AdmobHelperScopedRegistry.EnsureScopes(RegistryScopes);

            activeCallback = onComplete;
            activeAddRequest = Client.Add(PackageName);
            EditorApplication.update += PollAddRequest;
        }

        private static void PollAddRequest()
        {
            if (activeAddRequest == null || !activeAddRequest.IsCompleted) return;
            EditorApplication.update -= PollAddRequest;

            if (activeAddRequest.Status == StatusCode.Success && !string.IsNullOrEmpty(activeAddRequest.Result?.resolvedPath))
            {
                SetDefineSymbol(true);
                EditorPrefs.SetString(PrefKey(), InstallStatus.Installed.ToString());
                activeCallback?.Invoke(true, "AdMob package resolved.");
            }
            else
            {
                EditorPrefs.SetString(PrefKey(), InstallStatus.InstallFailed.ToString());
                activeCallback?.Invoke(false, activeAddRequest.Error?.message ?? "Package did not resolve.");
            }
            activeAddRequest = null;
        }

        public static void Uninstall()
        {
            SetDefineSymbol(false);
            EditorPrefs.SetString(PrefKey(), InstallStatus.NotInstalled.ToString());
            try { Client.Remove(PackageName); } catch { }
        }

        private static bool HasDefineSymbol(BuildTargetGroup group)
        {
            var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group);
            foreach (var d in defines.Split(';'))
                if (d.Trim() == DefineSymbol) return true;
            return false;
        }

        private static void SetDefineSymbol(bool enabled)
        {
            foreach (var group in new[] { BuildTargetGroup.Android, BuildTargetGroup.iOS, BuildTargetGroup.Standalone })
            {
                var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group)
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                var set = new System.Collections.Generic.List<string>(defines);

                if (enabled && !set.Contains(DefineSymbol)) set.Add(DefineSymbol);
                if (!enabled) set.Remove(DefineSymbol);

                PlayerSettings.SetScriptingDefineSymbolsForGroup(group, string.Join(";", set));
            }
        }

        private static BuildTargetGroup GetActiveMobileGroup() =>
            EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS ? BuildTargetGroup.iOS : BuildTargetGroup.Android;

        private static string PrefKey() => "AdmobHelper." + UnityEngine.Application.dataPath.GetHashCode().ToString("X8") + ".Status";
    }
}
