using System.Collections.Generic;
using EchoChamber.Data;
using EchoChamber.Reasoning;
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
        private Assessment assessment;
        private EvidenceRecord selectedEvidence;
        private string feedback = "";
        private static readonly string[] Terms = { "Unorthodox conduct", "Departure from advice", "Non-compliance", "Unlawful conduct", "Aggravated conduct", "Insidious behaviour" };
        private static readonly LegalRule[] Rules = {
            new("A1 — Unauthorised acquisition (+1)", "Shop surveillance", InformationSource.CCTV, CaseStage.Event, Operation.Escalate, 1),
            new("A2 — Admission of intent (+1)", "Police interview", InformationSource.Audio, CaseStage.Case, Operation.Escalate, 1),
            new("A3 — Statutory theft classification (set 3)", "Court record", InformationSource.OfficialRecords, CaseStage.Case, Operation.Set, 3),
            new("A4 — Material deprivation (-1)", "Prior consultation", InformationSource.Medical, CaseStage.Event, Operation.Mitigate, 1),
            new("A5 — Conviction floor (minimum 2)", "Court record", InformationSource.OfficialRecords, CaseStage.Case, Operation.Minimum, 2),
            new("A6 — Documented recovery (maximum 2)", "Follow-up assessment", InformationSource.Medical, CaseStage.EventsAfter, Operation.Maximum, 2)
        };
        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            if (stylesheet != null && !root.styleSheets.Contains(stylesheet)) root.styleSheets.Add(stylesheet);
            opened.Clear(); profile.Clear(); stage = CaseStage.Event;
            assessment = new Assessment(1, Terms.Length - 1); selectedEvidence = null; feedback = "";
            var shell = root.Q<VisualElement>("shell");
            if (shell == null) { Debug.LogError("Missing case layout.", this); return; }
            shell.Q<Label>("case-id").text = caseData == null ? "No case assigned. Run Echo Chamber > Configure Case Prototype." : "CASE #" + caseData.caseId;
            var tabs = shell.Q<VisualElement>("tabs");
            tabs.Clear();
            if (caseData == null) return;
            tabs.Add(new Button(ShowAssessment) { text = "Assessment" });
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
        private void ShowAssessment()
        {
            var content = root.Q<ScrollView>("content");
            content.Clear();
            content.Add(new Label("ASSESSMENT — " + Terms[assessment.Current]));
            content.Add(new Label("1. Select retrieved evidence"));
            foreach (var record in caseData.records)
            {
                if (!opened.Contains(record)) continue;
                var evidence = record;
                content.Add(new Button(() => { selectedEvidence = evidence; feedback = ""; ShowAssessment(); }) {
                    text = (selectedEvidence == evidence ? "[Selected] " : "") + evidence.title });
            }
            if (opened.Count == 0) content.Add(new Label("Retrieve evidence in the case tabs first."));
            if (selectedEvidence != null)
            {
                var description = new Label(selectedEvidence.description);
                description.AddToClassList("description"); content.Add(description);
            }
            content.Add(new Label("2. Cite applicable legislation"));
            foreach (var rule in Rules)
            {
                var legal = rule;
                content.Add(new Button(() => {
                    feedback = assessment.TryAdd(selectedEvidence, legal, opened)
                        ? "Justification accepted." : "Rejected: evidence does not support this rule, or rule already applied.";
                    ShowAssessment();
                }) { text = legal.Citation });
            }
            var status = new Label(feedback); status.AddToClassList("description"); content.Add(status);
            content.Add(new Label("3. Ordered justification record"));
            content.Add(new Label("Initial: " + Terms[assessment.Initial]));
            for (int i = 0; i < assessment.Steps.Count; i++)
            {
                int index = i;
                var step = assessment.Steps[i];
                var entry = new VisualElement(); entry.AddToClassList("record");
                var label = new Label((i+1) + ". " + step.Evidence.title + " / " + step.Rule.Citation + "\n" + Terms[assessment.Evaluate(i)] + " -> " + Terms[assessment.Evaluate(i+1)]);
                label.AddToClassList("description"); entry.Add(label);
                var up = new Button(() => { assessment.Move(index, -1); ShowAssessment(); }) { text = "Move up" }; up.SetEnabled(i > 0); entry.Add(up);
                var down = new Button(() => { assessment.Move(index, 1); ShowAssessment(); }) { text = "Move down" }; down.SetEnabled(i < assessment.Steps.Count - 1); entry.Add(down);
                entry.Add(new Button(() => { assessment.Remove(index); ShowAssessment(); }) { text = "Remove" });
                content.Add(entry);
            }
            content.Add(new Label("4. Outcome eligibility (prototype)"));
            content.Add(new Label("Grant parole: " + (assessment.Steps.Count > 0 && assessment.Current <= 2 ? "Eligible" : "Unavailable")));
            content.Add(new Label("Continue detention: " + (assessment.Steps.Count > 0 && assessment.Current >= 3 ? "Eligible" : "Unavailable")));
            content.Add(new Label("Refer for review: " + (assessment.Current >= 4 ? "Eligible" : "Unavailable")));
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