using System;
using UnityEngine;

namespace EchoChamber.Data
{
    public enum CaseStage { Event, Case, EventsAfter }
    public enum InformationSource { CCTV, Audio, Medical, OfficialRecords, Employment, Correspondence }
    public enum PersonalField { Name, Sex, Age, Occupation }
    [Serializable] public sealed class PersonalDiscovery
    {
        public PersonalField field;
        public string value;
    }
    [Serializable] public sealed class EvidenceSentence
    {
        public string text;
        public string[] ruleIds = Array.Empty<string>();
    }
    [Serializable] public sealed class EvidenceRecord
    {
        public CaseStage stage;
        public InformationSource source;
        public string title;
        public string[] ruleIds = Array.Empty<string>();
        public EvidenceSentence[] sentences = Array.Empty<EvidenceSentence>();
        [TextArea(3, 8)] public string description;
        public PersonalDiscovery[] discoveries = Array.Empty<PersonalDiscovery>();
    }
    [CreateAssetMenu(menuName = "Echo Chamber/Prisoner Case")]
    public sealed class PrisonerCase : ScriptableObject
    {
        public string caseId = "0001";
        [Range(0, 5)] public int originalClassification = 3;
        public EvidenceRecord[] records = Array.Empty<EvidenceRecord>();
    }
}