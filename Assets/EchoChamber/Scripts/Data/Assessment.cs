using System;
using System.Collections.Generic;
using EchoChamber.Data;

namespace EchoChamber.Reasoning
{
    public enum Operation { Escalate, Mitigate, Set, Minimum, Maximum }
    public sealed class LegalRule
    {
        public readonly string Citation, EvidenceTitle;
        public string Id => Citation.Split(' ')[0];
        public readonly InformationSource Source;
        public readonly CaseStage Stage;
        public readonly Operation Operation;
        public readonly int Value;
        public LegalRule(string citation, string title, InformationSource source, CaseStage stage, Operation operation, int value)
        { Citation = citation; EvidenceTitle = title; Source = source; Stage = stage; Operation = operation; Value = value; }
        public bool Matches(EvidenceRecord record, EvidenceSentence sentence) => record != null && sentence != null && record.sentences != null && Array.IndexOf(record.sentences, sentence) >= 0 && sentence.ruleIds != null && Array.IndexOf(sentence.ruleIds, Id) >= 0;
        public int Apply(int current, int maximum)
        {
            int next = Operation switch {
                Operation.Escalate => current + Value, Operation.Mitigate => current - Value,
                Operation.Set => Value, Operation.Minimum => Math.Max(current, Value),
                Operation.Maximum => Math.Min(current, Value), _ => current };
            return Math.Max(0, Math.Min(maximum, next));
        }
    }
    public sealed class JustificationStep
    {
        public readonly EvidenceRecord Evidence;
        public readonly LegalRule Rule;
        public readonly EvidenceSentence Sentence;
        public JustificationStep(EvidenceRecord evidence, EvidenceSentence sentence, LegalRule rule) { Evidence = evidence; Sentence = sentence; Rule = rule; }
    }
    public sealed class Assessment
    {
        private readonly List<JustificationStep> steps = new();
        public IReadOnlyList<JustificationStep> Steps => steps.AsReadOnly();
        public readonly int Initial, Maximum;
        public readonly int JustificationLimit;
        public bool HasCapacity => steps.Count < JustificationLimit;
        public Assessment(int initial, int maximum, int justificationLimit = int.MaxValue) { JustificationLimit = Math.Max(0, justificationLimit); Maximum = Math.Max(0, maximum); Initial = Math.Max(0, Math.Min(Maximum, initial)); }
        public bool TryAdd(EvidenceRecord evidence, EvidenceSentence sentence, LegalRule rule, ISet<EvidenceRecord> retrieved)
        {
            if (!HasCapacity || rule == null || evidence == null || !retrieved.Contains(evidence) || !rule.Matches(evidence, sentence)) return false;
            if (steps.Exists(s => s.Rule.Citation == rule.Citation)) return false;
            steps.Add(new JustificationStep(evidence, sentence, rule)); return true;
        }
        public void Remove(int index) => steps.RemoveAt(index);
        public void Move(int index, int offset)
        {
            int target = index + offset;
            if (index < 0 || index >= steps.Count || target < 0 || target >= steps.Count) return;
            var step = steps[index]; steps.RemoveAt(index); steps.Insert(target, step);
        }
        public int Evaluate(int count)
        {
            int result = Initial;
            for (int i = 0; i < Math.Min(count, steps.Count); i++) result = steps[i].Rule.Apply(result, Maximum);
            return result;
        }
        public int Current => Evaluate(steps.Count);
    }
}
