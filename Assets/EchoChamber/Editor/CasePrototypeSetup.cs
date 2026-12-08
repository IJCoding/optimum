using EchoChamber.Data;
using EchoChamber.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EchoChamber.Editor
{
    public static class CasePrototypeSetup
    {
        [MenuItem("Echo Chamber/Configure Case Prototype")]
        public static void Configure()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            const string root = "Assets/EchoChamber/";
            var scene = EditorSceneManager.OpenScene(root + "Scenes/Prototype.unity");
            var controller = Object.FindFirstObjectByType<PrototypeUIController>();
            if (controller == null) { Debug.LogError("Prototype controller missing."); return; }
            if (!AssetDatabase.IsValidFolder(root + "Data/Cases"))
            {
                if (!AssetDatabase.IsValidFolder(root + "Data")) AssetDatabase.CreateFolder(root.TrimEnd('/'), "Data");
                AssetDatabase.CreateFolder(root + "Data", "Cases");
            }
            const string path = root + "Data/Cases/TestCase.asset";
            var data = AssetDatabase.LoadAssetAtPath<PrisonerCase>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<PrisonerCase>();
                data.records = new[] {
                    new EvidenceRecord { stage = CaseStage.Event, source = InformationSource.CCTV, title = "Shop surveillance", description = "Subject places food in a coat and leaves without paying." },
                    new EvidenceRecord { stage = CaseStage.Event, source = InformationSource.Medical, title = "Prior consultation", description = "Patient reports irregular access to food." },
                    new EvidenceRecord { stage = CaseStage.Case, source = InformationSource.Audio, title = "Police interview", description = "Subject: My name is Daniel Mercer. I knew what I was doing.", discoveries = new[] { new PersonalDiscovery { field = PersonalField.Name, value = "Daniel Mercer" } } },
                    new EvidenceRecord { stage = CaseStage.Case, source = InformationSource.OfficialRecords, title = "Court record", description = "Subject convicted of theft." },
                    new EvidenceRecord { stage = CaseStage.EventsAfter, source = InformationSource.CCTV, title = "Prison interview observation", description = "Subject remains seated and looks down when discussing release." },
                    new EvidenceRecord { stage = CaseStage.EventsAfter, source = InformationSource.Medical, title = "Follow-up assessment", description = "Nutritional health has improved." }
                };
                AssetDatabase.CreateAsset(data, path);
            }
            var so = new SerializedObject(controller);
            so.FindProperty("caseData").objectReferenceValue = data;
            so.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }
    }
}