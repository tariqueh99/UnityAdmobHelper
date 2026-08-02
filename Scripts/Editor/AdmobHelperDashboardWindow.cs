using UnityEditor;
using UnityEngine;

namespace AdmobHelper.EditorTools
{
    public class AdmobHelperDashboardWindow : EditorWindow
    {
        [MenuItem("AdmobHelper/Dashboard")]
        public static void Open()
        {
            var win = GetWindow<AdmobHelperDashboardWindow>("AdmobHelper Dashboard");
            win.minSize = new Vector2(500, 560);
        }

        private AdmobHelperConfig config;
        private string statusMessage = "";
        private Vector2 scroll;

        private void OnEnable()
        {
            TryFindConfig();
            if (config == null) CreateConfigAsset();
        }

        private void TryFindConfig()
        {
            var guids = AssetDatabase.FindAssets("t:AdmobHelperConfig");
            if (guids.Length > 0)
                config = AssetDatabase.LoadAssetAtPath<AdmobHelperConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        private void OnGUI()
        {
            var titleStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 16 };
            EditorGUILayout.LabelField("AdmobHelper", titleStyle);
            EditorGUILayout.LabelField("Install AdMob, set up the scene, then fill in your keys.", EditorStyles.miniLabel);
            EditorGUILayout.Space(10);

            scroll = EditorGUILayout.BeginScrollView(scroll);

            DrawInstallSection();
            EditorGUILayout.Space(12);
            DrawSceneSection();
            EditorGUILayout.Space(12);
            DrawConfigSection();

            EditorGUILayout.EndScrollView();

            if (!string.IsNullOrEmpty(statusMessage))
                EditorGUILayout.HelpBox(statusMessage, MessageType.Info);
        }

        private void DrawInstallSection()
        {
            EditorGUILayout.LabelField("1. Install AdMob SDK", EditorStyles.boldLabel);
            var status = AdmobHelperInstaller.GetStatus();

            using (new EditorGUILayout.HorizontalScope())
            {
                DrawStatusBadge(status);
                GUILayout.FlexibleSpace();

                using (new EditorGUI.DisabledScope(status == InstallStatus.Installing || status == InstallStatus.Installed))
                {
                    if (GUILayout.Button("Install AdMob", GUILayout.Width(140)))
                    {
                        statusMessage = "Installing AdMob...";
                        AdmobHelperInstaller.Install((success, message) =>
                        {
                            statusMessage = message;
                            Repaint();
                        });
                    }
                }

                if (status == InstallStatus.Installed && GUILayout.Button("Uninstall", GUILayout.Width(90)))
                    AdmobHelperInstaller.Uninstall();
            }
        }

        private void DrawStatusBadge(InstallStatus status)
        {
            string label; Color color;
            switch (status)
            {
                case InstallStatus.Installed: label = "● Installed"; color = Color.green; break;
                case InstallStatus.Installing: label = "● Installing…"; color = Color.yellow; break;
                case InstallStatus.InstallFailed: label = "● Failed"; color = Color.red; break;
                default: label = "○ Not installed"; color = Color.gray; break;
            }
            var prevColor = GUI.color;
            GUI.color = color;
            EditorGUILayout.LabelField(label, GUILayout.Width(120));
            GUI.color = prevColor;
        }

        private void DrawSceneSection()
        {
            EditorGUILayout.LabelField("2. Scene Setup", EditorStyles.boldLabel);
            var manager = Object.FindObjectOfType<AdmobHelperManager>();
            var label = manager != null ? "AdmobHelper Object In Scene ✓" : "Setup AdmobHelper In Scene";
            using (new EditorGUI.DisabledScope(manager != null))
            {
                if (GUILayout.Button(label, GUILayout.Height(26)))
                    SetupScene();
            }
        }

        private void DrawConfigSection()
        {
            EditorGUILayout.LabelField("3. Config & Keys", EditorStyles.boldLabel);

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("Config asset:", GUILayout.Width(90));
                var newConfig = (AdmobHelperConfig)EditorGUILayout.ObjectField(config, typeof(AdmobHelperConfig), false);
                if (newConfig != config) config = newConfig;
            }

            if (config == null)
            {
                EditorGUILayout.HelpBox("No AdmobHelperConfig asset found.", MessageType.Warning);
                if (GUILayout.Button("Create AdmobHelperConfig Asset", GUILayout.Height(28)))
                    CreateConfigAsset();
                return;
            }

            EditorGUILayout.HelpBox("Every ID below is Google's public test ID, not a real one. Ads will work for testing but you must replace every field with your own real AdMob App ID and ad unit IDs before you publish.", MessageType.Warning);

            var so = new SerializedObject(config);

            EditorGUILayout.Space(4);
            EditorGUILayout.PropertyField(so.FindProperty("TestMode"));
            EditorGUILayout.PropertyField(so.FindProperty("AutoInitializeOnStart"));

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Android", EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope("box"))
            {
                EditorGUILayout.PropertyField(so.FindProperty("AndroidAppId"), new GUIContent("App ID"));
                EditorGUILayout.PropertyField(so.FindProperty("AndroidBannerId"), new GUIContent("Banner Ad Unit ID"));
                EditorGUILayout.PropertyField(so.FindProperty("AndroidInterstitialId"), new GUIContent("Interstitial Ad Unit ID"));
                EditorGUILayout.PropertyField(so.FindProperty("AndroidRewardedId"), new GUIContent("Rewarded Ad Unit ID"));
                EditorGUILayout.PropertyField(so.FindProperty("AndroidRewardedInterstitialId"), new GUIContent("Rewarded Interstitial Ad Unit ID"));
                EditorGUILayout.PropertyField(so.FindProperty("AndroidAppOpenId"), new GUIContent("App Open Ad Unit ID"));
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("iOS", EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope("box"))
            {
                EditorGUILayout.PropertyField(so.FindProperty("IosAppId"), new GUIContent("App ID"));
                EditorGUILayout.PropertyField(so.FindProperty("IosBannerId"), new GUIContent("Banner Ad Unit ID"));
                EditorGUILayout.PropertyField(so.FindProperty("IosInterstitialId"), new GUIContent("Interstitial Ad Unit ID"));
                EditorGUILayout.PropertyField(so.FindProperty("IosRewardedId"), new GUIContent("Rewarded Ad Unit ID"));
                EditorGUILayout.PropertyField(so.FindProperty("IosRewardedInterstitialId"), new GUIContent("Rewarded Interstitial Ad Unit ID"));
                EditorGUILayout.PropertyField(so.FindProperty("IosAppOpenId"), new GUIContent("App Open Ad Unit ID"));
            }

            if (so.hasModifiedProperties) so.ApplyModifiedProperties();
        }

        private void CreateConfigAsset()
        {
            var asset = ScriptableObject.CreateInstance<AdmobHelperConfig>();
            const string dir = "Assets/AdmobHelper";
            if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets", "AdmobHelper");
            var path = AssetDatabase.GenerateUniqueAssetPath(dir + "/AdmobHelperConfig.asset");
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            config = asset;
            EditorGUIUtility.PingObject(asset);
        }

        private void SetupScene()
        {
            var manager = Object.FindObjectOfType<AdmobHelperManager>();
            GameObject go;
            if (manager != null)
            {
                go = manager.gameObject;
            }
            else
            {
                go = new GameObject("AdmobHelper");
                manager = go.AddComponent<AdmobHelperManager>();
                Undo.RegisterCreatedObjectUndo(go, "Setup AdmobHelper");
            }

            if (config == null) TryFindConfig();
            if (config == null) CreateConfigAsset();

            if (config != null)
            {
                var so = new SerializedObject(manager);
                var configProp = so.FindProperty("config");
                if (configProp != null && configProp.objectReferenceValue == null)
                {
                    configProp.objectReferenceValue = config;
                    so.ApplyModifiedProperties();
                }
            }

            Selection.activeGameObject = go;
            statusMessage = "AdmobHelper scene object is set up.";
        }
    }
}
