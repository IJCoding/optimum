using System.IO;
using EchoChamber.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace EchoChamber.Editor
{
    public static class PrototypeSetup
    {
        private const string Root = "Assets/EchoChamber/";
        [MenuItem("Echo Chamber/Create Foundation Scene")]
        public static void Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var scenePath = Root + "Scenes/Prototype.unity";
            if (File.Exists(scenePath))
            {
                EditorUtility.DisplayDialog("Echo Chamber", "Prototype scene already exists. No files overwritten.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            foreach (var folder in new[] {"Scenes","Scripts/Data","Scripts/Systems","Scripts/Gameplay","Scripts/UI","UI/Layouts","UI/Styles","Data/Cases","Data/Fragments","Audio/Music","Audio/SFX","Art","Settings"})
                Directory.CreateDirectory(Root + folder);
            AssetDatabase.Refresh();
            var layout = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Root + "UI/Layouts/Prototype.uxml");
            var style = AssetDatabase.LoadAssetAtPath<StyleSheet>(Root + "UI/Styles/Prototype.uss");
            if (layout == null || style == null) { Debug.LogError("Prototype UI assets missing."); return; }
            var panelPath = Root + "Settings/PrototypePanelSettings.asset";
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(panelPath);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                panel.referenceResolution = new Vector2Int(1920, 1080);
                AssetDatabase.CreateAsset(panel, panelPath);
            }
            // Attach the stylesheet to the UXML through its importer-independent runtime controller.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var go = new GameObject("Prototype UI");
            go.SetActive(false);
            var document = go.AddComponent<UIDocument>();
            document.panelSettings = panel;
            document.visualTreeAsset = layout;
            var controller = go.AddComponent<PrototypeUIController>();
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("stylesheet").objectReferenceValue = style;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Echo Chamber foundation scene created. Enter Play Mode and test the button.");
        }
    }
}