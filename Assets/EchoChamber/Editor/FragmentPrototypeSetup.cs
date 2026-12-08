using EchoChamber.Data;
using UnityEditor;
using UnityEngine;

namespace EchoChamber.Editor
{
    public static class FragmentPrototypeSetup
    {
        [MenuItem("Echo Chamber/Create Test Sentence Fragments")]
        public static void Create()
        {
            const string parent = "Assets/EchoChamber";
            if (!AssetDatabase.IsValidFolder(parent + "/Data"))
                AssetDatabase.CreateFolder(parent, "Data");
            const string folder = parent + "/Data/Fragments";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder(parent + "/Data", "Fragments");
            Add(folder, "ObservedTheft", FragmentType.Evidence, "The subject left the shop without paying for food.");
            Add(folder, "FoodInsecurity", FragmentType.Evidence, "The subject reported irregular access to food.");
            Add(folder, "Circumstantial", FragmentType.Interpretation, "The offence may have been influenced by personal circumstances.");
            Add(folder, "Deliberate", FragmentType.Interpretation, "The conduct may indicate deliberate disregard for the law.");
            Add(folder, "UncertainRisk", FragmentType.Judgement, "The available information is insufficient to establish future risk.");
            Add(folder, "ContinuingConcern", FragmentType.Judgement, "The available information leaves concerns about reoffending.");
            Add(folder, "Release", FragmentType.Recommendation, "The subject should be considered for parole.");
            Add(folder, "Detain", FragmentType.Recommendation, "The subject should remain in custody.");
            AssetDatabase.SaveAssets();
            Debug.Log("Test sentence fragments available in " + folder);
        }

        private static void Add(string folder, string name, FragmentType type, string value)
        {
            var path = folder + "/" + name + ".asset";
            if (AssetDatabase.LoadAssetAtPath<SentenceFragment>(path) != null) return;
            var fragment = ScriptableObject.CreateInstance<SentenceFragment>();
            var serialized = new SerializedObject(fragment);
            serialized.FindProperty("fragmentType").enumValueIndex = (int)type;
            serialized.FindProperty("fragmentText").stringValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(fragment, path);
        }
    }
}
