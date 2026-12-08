using System.Collections.Generic;
using EchoChamber.Data;
using UnityEngine;
using UnityEngine.UIElements;
namespace EchoChamber.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class PrototypeUIController : MonoBehaviour
    {
        [SerializeField] private StyleSheet stylesheet;
        [SerializeField] private PrisonerCase caseData;
        private VisualElement root;
        private readonly HashSet<EvidenceRecord> opened = new();
        private readonly Dictionary<PersonalField, List<string>> profile = new();
        private CaseStage stage;
        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            if (stylesheet != null && !root.styleSheets.Contains(stylesheet)) root.styleSheets.Add(stylesheet);
            opened.Clear(); profile.Clear(); stage = CaseStage.Event;
            var shell = root.Q<VisualElement>("shell");
            if (shell == null) { Debug.LogError("Missing case layout.", this); return; }
            shell.Q<Label>("case-id").text = caseData == null ? "No case assigned. Run Echo Chamber > Configure Case Prototype." : "CASE #" + caseData.caseId;
            var tabs = shell.Q<VisualElement>("tabs");
            tabs.Clear();
            if (caseData == null) return;
            tabs.Add(new Button(ShowProfile) { text = "Personal Information" });
            foreach (CaseStage item in System.Enum.GetValues(typeof(CaseStage)))
            {
                var selected = item;
                tabs.Add(new Button(() => { stage = selected; ShowStage(); }) { text = StageName(item) });
            }
            ShowStage();
        }
        private void OnDisable() { root?.Q<VisualElement>("tabs")?.Clear(); root?.Q<ScrollView>("content")?.Clear(); root = null; }
        private static string StageName(CaseStage value) => value switch { CaseStage.Event => "The Event", CaseStage.Case => "The Case", _ => "The Events After" };
        private void ShowStage()
        {
            var content = root.Q<ScrollView>("content");
            content.Clear();
            content.Add(new Label(StageName(stage)));
            foreach (InformationSource source in System.Enum.GetValues(typeof(InformationSource)))
            {
                bool headingAdded = false;
                foreach (var record in caseData.records)
                {
                    if (record == null || record.stage != stage || record.source != source) continue;
                    if (!headingAdded) { var h = new Label(source == InformationSource.OfficialRecords ? "Official records" : source.ToString()); h.AddToClassList("source"); content.Add(h); headingAdded = true; }
                    var entry = new VisualElement();
                    entry.AddToClassList("record");
                    entry.Add(new Label(record.title));
                    if (opened.Contains(record))
                    {
                        var description = new Label(record.description);
                        description.AddToClassList("description"); entry.Add(description);
                    }
                    else entry.Add(new Button(() => { Reveal(record); ShowStage(); }) { text = "Read record" });
                    content.Add(entry);
                }
            }
            if (content.childCount == 1) content.Add(new Label("No records available."));
        }
        private void Reveal(EvidenceRecord record)
        {
            if (!opened.Add(record)) return;
            foreach (var discovery in record.discoveries)
            {
                if (discovery == null || string.IsNullOrWhiteSpace(discovery.value)) continue;
                if (!profile.TryGetValue(discovery.field, out var values)) profile[discovery.field] = values = new List<string>();
                var claim = discovery.value + " — " + record.title;
                if (!values.Contains(claim)) values.Add(claim);
            }
        }
        private void ShowProfile()
        {
            var content = root.Q<ScrollView>("content");
            content.Clear(); content.Add(new Label("Personal Information"));
            foreach (PersonalField field in System.Enum.GetValues(typeof(PersonalField)))
            {
                var label = new Label(field + ": " + (profile.TryGetValue(field, out var values) ? string.Join("\n", values) : "UNKNOWN"));
                label.AddToClassList("description"); content.Add(label);
            }
        }
    }
}