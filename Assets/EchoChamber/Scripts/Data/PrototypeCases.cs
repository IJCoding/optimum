using UnityEngine;
namespace EchoChamber.Data
{
    public static class PrototypeCases
    {
        private static EvidenceRecord Record(CaseStage stage, InformationSource source, string title, string description, string name = null, params string[] tags)
        {
            return new EvidenceRecord { stage = stage, source = source, title = title, description = description, sentences = BuildSentences(description, tags),
                discoveries = name == null ? System.Array.Empty<PersonalDiscovery>() : new[] { new PersonalDiscovery { field = PersonalField.Name, value = name } } };
        }
        private static EvidenceSentence[] BuildSentences(string description, string[] tags)
        {
            var parts = System.Text.RegularExpressions.Regex.Split(description, @"(?<=[.!?])\s+");
            var result = new EvidenceSentence[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                result[i] = new EvidenceSentence { text = parts[i], ruleIds = i == parts.Length - 1 ? tags : System.Array.Empty<string>() };
            return result;
        }
        public static void PrepareOriginal(PrisonerCase c)
        {
            foreach (var record in c.records)
            {
                if (record == null || (record.sentences != null && record.sentences.Length > 0)) continue;
                string[] tags = record.title switch {
                    "Shop surveillance" => new[] { "A1" },
                    "Police interview" => new[] { "A2" },
                    "Court record" => new[] { "A3", "A5" },
                    "Prior consultation" => new[] { "A4" },
                    "Follow-up assessment" => new[] { "A6" },
                    _ => System.Array.Empty<string>()
                };
                record.sentences = BuildSentences(record.description, tags);
            }
        }
        public static PrisonerCase Create(int number)
        {
            var c = ScriptableObject.CreateInstance<PrisonerCase>();
            c.caseId = number.ToString("D4");
            c.originalClassification = number == 2 ? 4 : 3;
            c.records = number == 2 ? new[] {
                Record(CaseStage.Event, InformationSource.CCTV, "Station footage", "Another passenger approaches with a raised fist. Subject pushes them away, then strikes again after they retreat.", null, "A7"),
                Record(CaseStage.Event, InformationSource.Medical, "Emergency examination", "Clinician documents injuries consistent with an initial attack on the subject.", null, "A8"),
                Record(CaseStage.Case, InformationSource.Audio, "Recorded questioning", "My name is Mara Ellis. I chose to strike again because I was angry.", "Mara Ellis", "A2"),
                Record(CaseStage.Case, InformationSource.OfficialRecords, "Assault judgment", "Convicted of assault. Court classified the offence as aggravated conduct.", null, "A5", "A9"),
                Record(CaseStage.EventsAfter, InformationSource.Medical, "Behavioural assessment", "Clinician documents sustained improvement in impulse control.", null, "A6"),
                Record(CaseStage.EventsAfter, InformationSource.Correspondence, "Family letter", "A relative offers accommodation on release.")
            } : new[] {
                Record(CaseStage.Event, InformationSource.OfficialRecords, "Access audit", "Restricted documents were exported without authorisation.", null, "A10"),
                Record(CaseStage.Event, InformationSource.Correspondence, "Internal warning", "Subject reported a suspected contamination risk through internal channels before disclosure.", null, "A11"),
                Record(CaseStage.Case, InformationSource.Audio, "Interview transcript", "I am Robin Shaw. I knowingly sent the documents outside the institution.", "Robin Shaw", "A2"),
                Record(CaseStage.Case, InformationSource.OfficialRecords, "Disclosure judgment", "Convicted of unauthorised disclosure; classification unlawful conduct.", null, "A5", "A12"),
                Record(CaseStage.EventsAfter, InformationSource.Medical, "Clinical review", "Clinician documents sustained recovery from stress-related symptoms.", null, "A6"),
                Record(CaseStage.EventsAfter, InformationSource.Employment, "Employment correspondence", "Former employer refuses reinstatement.")
            };
            return c;
        }
    }
}
