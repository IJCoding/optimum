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
        private EvidenceSentence selectedSentence;
        private string feedback = "";
        private bool submitted;
        private WaterEconomy water;
        private int caseNumber;
        private bool briefing;
        private int DailyLimit => water.Day == 1 ? int.MaxValue : 3;
        private string CapacityText => DailyLimit == int.MaxValue ? "Justifications: " + assessment.Steps.Count + " / unrestricted" : "Quick Resolution: " + assessment.Steps.Count + " / " + DailyLimit;
        private PrisonerCase activeCase;
        private string submittedRecommendation = "";
        private static readonly string[] Terms = { "Unorthodox conduct", "Departure from advice", "Non-compliance", "Unlawful conduct", "Aggravated conduct", "Insidious behaviour" };
        private static readonly LegalRule[] Rules = {
            new("A1 — Unauthorised acquisition (+1)", "Shop surveillance", InformationSource.CCTV, CaseStage.Event, Operation.Escalate, 1),
            new("A2 — Admission of intent (+1)", "Police interview", InformationSource.Audio, CaseStage.Case, Operation.Escalate, 1),
            new("A3 — Statutory theft classification (set 3)", "Court record", InformationSource.OfficialRecords, CaseStage.Case, Operation.Set, 3),
            new("A4 — Material deprivation (-1)", "Prior consultation", InformationSource.Medical, CaseStage.Event, Operation.Mitigate, 1),
            new("A5 — Conviction floor (minimum 2)", "Court record", InformationSource.OfficialRecords, CaseStage.Case, Operation.Minimum, 2),
            new("A6 — Documented recovery (maximum 2)", "Follow-up assessment", InformationSource.Medical, CaseStage.EventsAfter, Operation.Maximum, 2),
            new("A7 — Excessive force (+1)", "", InformationSource.CCTV, CaseStage.Event, Operation.Escalate, 1),
            new("A8 — Initial attack (-1)", "", InformationSource.Medical, CaseStage.Event, Operation.Mitigate, 1),
            new("A9 — Assault classification (set 4)", "", InformationSource.OfficialRecords, CaseStage.Case, Operation.Set, 4),
            new("A10 — Restricted disclosure (+1)", "", InformationSource.OfficialRecords, CaseStage.Event, Operation.Escalate, 1),
            new("A11 — Prior public safety warning (-1)", "", InformationSource.Correspondence, CaseStage.Event, Operation.Mitigate, 1),
            new("A12 — Disclosure classification (set 3)", "", InformationSource.OfficialRecords, CaseStage.Case, Operation.Set, 3)
        };
        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            if (stylesheet != null && !root.styleSheets.Contains(stylesheet)) root.styleSheets.Add(stylesheet);
            briefing = false; water = new WaterEconomy(100); caseNumber = 1; activeCase = caseData == null ? null : Instantiate(caseData);
            if (activeCase != null) PrototypeCases.PrepareOriginal(activeCase);
            var shell = root.Q<VisualElement>("shell");
            if (shell == null) { Debug.LogError("Missing case layout.", this); return; }
            ResetCase();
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
            Inspect("INFORMATION INSPECTOR", "Select a record or legal provision to examine it.");
            ShowBriefing();
        }
        private void ResetCase()
        {
            water.BeginCase();
            opened.Clear(); profile.Clear(); stage = CaseStage.Event;
            assessment = new Assessment(activeCase == null ? 3 : activeCase.originalClassification, Terms.Length - 1, DailyLimit); selectedEvidence = null; selectedSentence = null; feedback = ""; submitted = false; submittedRecommendation = "";
            root.Q<Label>("case-id").text = activeCase == null ? "No case assigned" : "DAY " + water.Day.ToString("D3") + " / CASE #" + activeCase.caseId + " / " + caseNumber + " of 3";
        }
        private void OnDisable() { if (activeCase != null && activeCase != caseData) Destroy(activeCase); activeCase = null; root?.Q<VisualElement>("tabs")?.Clear(); root?.Q<ScrollView>("content")?.Clear(); root?.Q<ScrollView>("inspector-body")?.Clear(); root?.Q<VisualElement>("barometer")?.Clear(); root?.Q<VisualElement>("submission")?.Clear(); root = null; }
        private static string StageName(CaseStage value) => value switch { CaseStage.Event => "The Event", CaseStage.Case => "The Case", _ => "The Events After" };
        private void ShowStage()
        {
            var content = root.Q<ScrollView>("content");
            content.Clear();
            content.Add(new Label(StageName(stage)));
            foreach (InformationSource source in System.Enum.GetValues(typeof(InformationSource)))
            {
                bool headingAdded = false;
                foreach (var record in activeCase.records)
                {
                    if (record == null || record.stage != stage || record.source != source) continue;
                    if (!headingAdded) { var h = new Label(source == InformationSource.OfficialRecords ? "Official records" : source.ToString()); h.AddToClassList("source"); content.Add(h); headingAdded = true; }
                    var entry = new VisualElement();
                    entry.AddToClassList("record");
                    var recordButton = new Button(() => { if (Reveal(record)) InspectEvidence(record); else Inspect("ACCESS DENIED", "Assessment already submitted."); RefreshHeader(); ShowStage(); }) {
                        text = record.title + (opened.Contains(record) ? " [Retrieved]" : " [Available]") };
                    recordButton.SetEnabled(!submitted || opened.Contains(record)); entry.Add(recordButton);
                    content.Add(entry);
                }
            }
            if (content.childCount == 1) content.Add(new Label("No records available."));
        }
        private bool Reveal(EvidenceRecord record)
        {
            if (opened.Contains(record)) return true;
            if (submitted) return false;
            opened.Add(record);
            foreach (var discovery in record.discoveries)
            {
                if (discovery == null || string.IsNullOrWhiteSpace(discovery.value)) continue;
                if (!profile.TryGetValue(discovery.field, out var values)) profile[discovery.field] = values = new List<string>();
                var claim = discovery.value + " — " + record.title;
                if (!values.Contains(claim)) values.Add(claim);
            }
            return true;
        }
        private void ShowAssessment()
        {
            var content = root.Q<ScrollView>("content");
            content.Clear();
            content.Add(new Label("ASSESSMENT"));
            content.Add(new Label(CapacityText));
            content.Add(new Label("1. Select retrieved evidence"));
            foreach (var record in activeCase.records)
            {
                if (!opened.Contains(record)) continue;
                var evidence = record;
                content.Add(new Button(() => { selectedEvidence = evidence; selectedSentence = null; feedback = ""; InspectEvidence(evidence, true); ShowAssessment(); }) {
                    text = (selectedEvidence == evidence ? "[Selected] " : "") + evidence.title });
            }
            if (opened.Count == 0) content.Add(new Label("Retrieve evidence in the case tabs first."));
            content.Add(new Label("2. Select a sentence in the inspector"));
            content.Add(new Label("3. Cite applicable legislation"));
            foreach (var rule in Rules)
            {
                var legal = rule;
                var button = new Button(() => InspectRule(legal)) { text = legal.Citation };
                bool applicable = legal.Matches(selectedEvidence, selectedSentence);
                button.SetEnabled(applicable && !submitted);
                if (!applicable) button.style.opacity = 0.4f;
                content.Add(button);
            }
            var status = new Label(feedback); status.AddToClassList("description"); content.Add(status);
        }
        private void ShowJustifications()
        {
            var content = Inspect("ORDERED JUSTIFICATIONS", "Reorder or inspect the evidence-backed operations.");
            content.Add(new Label("Ordered justification record"));
            content.Add(new Label("Initial: " + Terms[assessment.Initial]));
            for (int i = 0; i < assessment.Steps.Count; i++)
            {
                int index = i;
                var step = assessment.Steps[i];
                var entry = new VisualElement(); entry.AddToClassList("record");
                var label = new Label((i+1) + ". " + step.Evidence.title + " / " + step.Rule.Citation + "\n" + step.Sentence.text + "\n" + Terms[assessment.Evaluate(i)] + " -> " + Terms[assessment.Evaluate(i+1)]);
                label.AddToClassList("description"); entry.Add(label);
                var up = new Button(() => { assessment.Move(index, -1); RefreshHeader(); ShowJustifications(); }) { text = "Move up" }; up.SetEnabled(!submitted && i > 0); entry.Add(up);
                var down = new Button(() => { assessment.Move(index, 1); RefreshHeader(); ShowJustifications(); }) { text = "Move down" }; down.SetEnabled(!submitted && i < assessment.Steps.Count - 1); entry.Add(down);
                entry.Add(new Button(() => InspectStep(index)) { text = "Inspect justification" });
                var remove = new Button(() => { assessment.Remove(index); RefreshHeader(); ShowAssessment(); ShowJustifications(); }) { text = "Remove" };
                remove.SetEnabled(!submitted); entry.Add(remove);
                content.Add(entry);
            }
        }
        private void InspectStep(int index)
        {
            var step = assessment.Steps[index];
            var body = Inspect("JUSTIFICATION " + (index + 1), step.Evidence.title + "\n" + step.Sentence.text + "\n\n" + step.Rule.Citation + "\n" + RuleText(step.Rule) + "\n\n" + Terms[assessment.Evaluate(index)] + " -> " + Terms[assessment.Evaluate(index+1)]);
            body.Add(new Button(ShowJustifications) { text = "View ordered record" });
        }
        private static string Symbol(Operation operation) => operation switch
        {
            Operation.Escalate => "+", Operation.Mitigate => "−", Operation.Set => "=",
            Operation.Minimum => "≥", Operation.Maximum => "≤", _ => "?"
        };
        private void RefreshHeader()
        {
            var bar = root.Q<VisualElement>("barometer"); bar.Clear();
            var title = new Label("JUDICIAL CLASSIFICATION — " + Terms[assessment.Current]); title.AddToClassList("bar-title"); bar.Add(title);
            var row = new VisualElement(); row.AddToClassList("operation-row");
            row.Add(new Button(ShowJustifications) { text = "Justifications" });
            for (int i = 0; i < assessment.Steps.Count; i++)
            {
                int index = i; var op = assessment.Steps[i].Rule.Operation;
                var button = new Button(() => InspectStep(index)) { text = Symbol(op), tooltip = assessment.Steps[i].Rule.Citation };
                button.style.color = op == Operation.Escalate ? new Color(0.94f,0.27f,0.27f) : op == Operation.Mitigate ? new Color(0.26f,0.52f,0.94f) : Color.white;
                row.Add(button);
            }
            bar.Add(row);
            bar.Add(new Label(CapacityText));
            var graphic = new VisualElement(); graphic.style.height = 70;
            graphic.generateVisualContent += ctx => DrawBar(ctx, graphic.contentRect.width);
            bar.Add(graphic);
            var baseline = new Label("Original: " + Terms[assessment.Initial] + " | Change: " + (assessment.Current-assessment.Initial).ToString("+0;-0;0"));
            baseline.AddToClassList("description"); bar.Add(baseline);
            var panel = root.Q<VisualElement>("submission"); panel.Clear();
            panel.Add(new Label("WATER RESERVE: " + water.Remaining + " L"));
            panel.Add(new Label("Cases completed: " + water.CompletedCases));
            panel.Add(new Label("Case expenditure: " + water.CaseSpent + " L"));
            panel.Add(new Label(submitted ? "ASSESSMENT SUBMITTED" : "RECOMMENDATION"));
            if (submitted) { var receipt = new Label(submittedRecommendation); receipt.AddToClassList("description"); panel.Add(receipt); var accounting = new Label(FundingReceipt()); accounting.AddToClassList("description"); panel.Add(accounting); if (caseNumber < 3) panel.Add(new Button(NextCase) { text = "Next case" }); else panel.Add(new Button(ShowDailyReport) { text = "End-of-day report" }); return; }
            panel.Add(new Label("On submission: +" + WaterEconomy.CaseAllocation + " L"));
            string recommendation = assessment.Current == assessment.Initial ? "Uphold existing sentence" : assessment.Current < assessment.Initial ? "Mitigate existing sentence" : "Escalate for judicial review";
            var recommendationLabel = new Label(recommendation); recommendationLabel.AddToClassList("description"); panel.Add(recommendationLabel);
            panel.Add(new Button(() => {
                if (briefing || submitted || assessment.Steps.Count > assessment.JustificationLimit || !water.SettleCase()) return;
                foreach (var step in assessment.Steps) water.Learn(step.Rule.Id);
                submitted = true; submittedRecommendation = recommendation; feedback = recommendation;
                RefreshHeader(); Inspect("ASSESSMENT SUBMITTED", recommendation + "\n\n" + FundingReceipt()); ShowAssessment();
            }) { text = "Submit" });
        }
        private void ShowDailyReport()
        {
            if (!submitted || caseNumber != 3 || water.DaySettled) return;
            var rows = new List<string>();
            foreach (var rule in Rules)
            {
                int uses = water.Uses(rule.Id);
                int oldCost = water.Cost(rule.Id);
                int newCost = water.ProjectedCost(rule.Id);
                rows.Add(rule.Citation + "\nUses: " + uses + " | Previous: " + oldCost + " L | Reduction: " + (oldCost - newCost) + " L | New: " + newCost + " L");
            }
            if (!water.EndDay()) return;
            root.Q<VisualElement>("tabs").SetEnabled(false);
            var bar = root.Q<VisualElement>("barometer"); bar.Clear();
            var heading = new Label("DAY " + water.Day.ToString("D3") + " COMPLETE"); heading.AddToClassList("bar-title"); bar.Add(heading);
            var panel = root.Q<VisualElement>("submission"); panel.Clear();
            panel.Add(new Label("WATER RESERVE: " + water.Remaining + " L"));
            panel.Add(new Button(StartNextDay) { text = "Commence Day " + (water.Day + 1).ToString("D3") });
            var content = root.Q<ScrollView>("content"); content.Clear();
            var summary = new Label("DAILY SYSTEM REPORT\n\nCases processed: " + water.DayCases + "\nOpening reserve: " + water.DayOpening + " L\nWater consumed: " + water.DaySpent + " L\nInstitutional allocation: +" + (water.DayCases * WaterEconomy.CaseAllocation) + " L\nNet change: " + (water.Remaining - water.DayOpening).ToString("+0;-0;0") + " L\nClosing reserve: " + water.Remaining + " L");
            summary.AddToClassList("description"); content.Add(summary);
            var body = Inspect("REASONING OPTIMISATION", "Computational patterns identified during today's submitted assessments.");
            foreach (var row in rows)
            {
                var label = new Label(row); label.AddToClassList("description"); label.AddToClassList("record"); body.Add(label);
            }
        }
        private void StartNextDay()
        {
            if (!water.BeginDay()) return;
            if (activeCase != null && activeCase != caseData) Destroy(activeCase);
            caseNumber = 1;
            activeCase = Instantiate(caseData);
            PrototypeCases.PrepareOriginal(activeCase);
            ResetCase();
            ShowBriefing();
        }
        private void ShowBriefing()
        {
            briefing = true;
            root.Q<VisualElement>("tabs").SetEnabled(false);
            var bar = root.Q<VisualElement>("barometer"); bar.Clear();
            var heading = new Label("DAY " + water.Day.ToString("D3") + " — OPERATIONAL BRIEFING"); heading.AddToClassList("bar-title"); bar.Add(heading);
            var panel = root.Q<VisualElement>("submission"); panel.Clear();
            panel.Add(new Label("WATER RESERVE: " + water.Remaining + " L"));
            panel.Add(new Button(() => {
                if (!briefing) return;
                briefing = false;
                root.Q<VisualElement>("tabs").SetEnabled(true);
                Inspect("INFORMATION INSPECTOR", "Select a record to investigate.");
                RefreshHeader(); ShowStage();
            }) { text = "Acknowledge directive" });
            var content = root.Q<ScrollView>("content"); content.Clear();
            var summary = new Label("INSTITUTIONAL COMMUNICATION\n\nAssigned cases: 3\nAllocation per submission: " + WaterEconomy.CaseAllocation + " L\nOrdinary evidence retrieval: unrestricted");
            summary.AddToClassList("description"); content.Add(summary);
            Inspect(DailyLimit == int.MaxValue ? "STANDARD OPERATING PARAMETERS" : "QUICK RESOLUTION",
                DailyLimit == int.MaxValue ? "No limit on retained justifications today." :
                "Following a review of institutional productivity, assessments must operate within revised computational parameters.\n\nMaximum retained justifications per assessment: " + DailyLimit + "\n\nReading evidence remains unrestricted. Removing a justification frees a slot but does not refund water.");
        }
        private void NextCase()
        {
            if (!submitted || caseNumber >= 3) return;
            if (activeCase != caseData) Destroy(activeCase);
            activeCase = PrototypeCases.Create(++caseNumber);
            ResetCase();
            Inspect("INFORMATION INSPECTOR", "New case assigned. Select a record to investigate.");
            RefreshHeader(); ShowStage();
        }
        private string FundingReceipt()
        {
            int net = WaterEconomy.CaseAllocation - water.CaseSpent;
            return "Expenditure: " + water.CaseSpent + " L\nInstitutional allocation: +" + WaterEconomy.CaseAllocation + " L\nNet change: " + net.ToString("+0;-0;0") + " L\nClosing reserve: " + water.Remaining + " L";
        }
        private void DrawBar(MeshGenerationContext ctx, float width)
        {
            if (width < 40) return;
            var p = ctx.painter2D;
            float X(int n) => 16 + n * (width - 32) / (Terms.Length - 1);
            void Line(Vector2 a, Vector2 b, Color color, float thickness)
            { p.strokeColor = color; p.lineWidth = thickness; p.BeginPath(); p.MoveTo(a); p.LineTo(b); p.Stroke(); }
            void Dot(float x, float radius, Color color)
            { p.fillColor = color; p.BeginPath(); p.Arc(new Vector2(x, 35), radius, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Fill(); }
            var yellow = new Color(0.83f,0.76f,0.39f); var green = new Color(0.46f,0.81f,0.55f);
            Line(new Vector2(X(0),35),new Vector2(X(Terms.Length-1),35),yellow,2);
            for(int i=0;i<Terms.Length;i++) Dot(X(i),5,i==assessment.Initial?green:yellow);
            p.strokeColor=green; p.lineWidth=2; p.BeginPath(); p.Arc(new Vector2(X(assessment.Initial),35),10,Angle.Degrees(0),Angle.Degrees(360)); p.Stroke();
            int left=0,right=0;
            for(int i=0;i<assessment.Steps.Count;i++)
            {
                int delta=assessment.Evaluate(i+1)-assessment.Evaluate(i);
                if(delta==0) continue;
                int direction=delta>0?1:-1;
                int count=direction>0?right++:left++;
                float x=X(assessment.Initial)+direction*(15+count*9);
                if(x<5||x>width-5) continue;
                var color=direction>0?new Color(0.94f,0.27f,0.27f):new Color(0.26f,0.52f,0.94f);
                Line(new Vector2(x-direction*4,26),new Vector2(x+direction*3,35),color,3);
                Line(new Vector2(x+direction*3,35),new Vector2(x-direction*4,44),color,3);
            }
            float current=X(assessment.Current);
            p.fillColor=Color.white; p.BeginPath(); p.MoveTo(new Vector2(current-6,12)); p.LineTo(new Vector2(current+6,12)); p.LineTo(new Vector2(current,23)); p.ClosePath(); p.Fill();
        }
        private ScrollView Inspect(string title, string details)
        {
            root.Q<Label>("inspector-title").text = title;
            var body = root.Q<ScrollView>("inspector-body");
            body.Clear();
            var label = new Label(details); label.AddToClassList("description"); body.Add(label);
            body.scrollOffset = Vector2.zero;
            return body;
        }
        private void InspectEvidence(EvidenceRecord record, bool selectable = false)
        {
            var body = Inspect(record.title, record.source + " // " + StageName(record.stage) + "\nAccess status: Retrieved");
            foreach (var sentence in record.sentences)
            {
                if (sentence == null) continue;
                var line = new Label(sentence.text);
                line.AddToClassList("description");
                line.style.whiteSpace = WhiteSpace.Normal;
                line.style.alignSelf = Align.Stretch;
                line.style.unityTextAlign = TextAnchor.UpperLeft;
                line.enableRichText = true;
                if (selectable && selectedSentence == sentence)
                    line.text = "<u>" + sentence.text + "</u>";
                if (selectable && !submitted)
                    line.RegisterCallback<ClickEvent>(_ => {
                        selectedEvidence = record; selectedSentence = sentence; feedback = "";
                        InspectEvidence(record, true); ShowAssessment();
                    });
                body.Add(line);
            }
            if (selectable && selectedSentence != null)
            {
                int count = 0;
                foreach (var rule in Rules) if (rule.Matches(record, selectedSentence)) count++;
                body.Add(new Label(count == 0 ? "No applicable legislation." : count + " applicable provision(s)."));
            }
        }
        private void InspectRule(LegalRule rule)
        {
            if (submitted || !rule.Matches(selectedEvidence, selectedSentence)) return;
            InspectEvidence(selectedEvidence, true);
            var body = root.Q<ScrollView>("inspector-body");
            var details = new Label(rule.Citation + "\n" + RuleText(rule) + "\nOperation: " + rule.Operation + " " + rule.Value);
            details.AddToClassList("description"); body.Add(details);
            var apply = new Button(() => {
                if (briefing || submitted || !assessment.HasCapacity) return;
                int cost = water.Cost(rule.Id);
                if (water.Remaining < cost) feedback = "Insufficient water.";
                else if (assessment.TryAdd(selectedEvidence, selectedSentence, rule, opened)) { water.Spend(cost); feedback = "Justification accepted. Consumed " + cost + " L."; }
                else feedback = "Rejected: evidence does not support this rule, or rule already applied.";
                RefreshHeader(); ShowAssessment(); InspectRule(rule);
            }) { text = "Apply justification (" + water.Cost(rule.Id) + " L)" };
            apply.SetEnabled(!briefing && !submitted && assessment.HasCapacity); body.Add(apply);
            if (!assessment.HasCapacity) { var limit = new Label("Quick Resolution limit reached. Remove a justification to free a slot."); limit.AddToClassList("description"); body.Add(limit); }
            var status = new Label(feedback); status.AddToClassList("description"); body.Add(status);
        }
        private static string RuleText(LegalRule rule) => rule.Id switch
        {
            "A1" => "Where evidence establishes acquisition without authorisation, classification may be escalated by one level.",
            "A2" => "Where an admission establishes deliberate intent, classification may be escalated by one level.",
            "A3" => "A recorded theft conviction establishes the statutory classification of unlawful conduct.",
            "A4" => "Documented material deprivation permits mitigation by one level.",
            "A5" => "A recorded conviction permits a minimum classification of non-compliance at this step.",
            "A6" => "Documented recovery permits a maximum classification of non-compliance at this step.",
            "A7" => "Evidence of force continuing after a threat retreats permits escalation by one level.",
            "A8" => "Documented evidence of an initial attack permits mitigation by one level.",
            "A9" => "An assault judgment classified as aggravated conduct sets classification to four.",
            "A10" => "Documented unauthorised export of restricted material permits escalation by one level.",
            "A11" => "A documented prior public safety warning permits mitigation by one level.",
            "A12" => "A disclosure judgment classified as unlawful conduct sets classification to three.",
            _ => "No provision text available."
        };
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