using System;
using System.Collections.Generic;
namespace EchoChamber.Reasoning
{
    public sealed class WaterEconomy
    {
        public const int RetrievalCost = 5;
        public const int CaseAllocation = 20;
        public int CompletedCases { get; private set; }
        public int CaseSpent { get; private set; }
        public bool CaseSettled { get; private set; }
        public void BeginCase() { CaseSpent = 0; CaseSettled = false; }
        public bool SettleCase() { if (CaseSettled) return false; CaseSettled = true; Remaining += CaseAllocation; CompletedCases++; return true; }
        public int Remaining { get; private set; }
        private readonly Dictionary<string,int> history = new();
        public WaterEconomy(int initial) { Remaining = Math.Max(0, initial); }
        public int Cost(string key) => Math.Max(2, 10 - 2 * Math.Min(4, history.TryGetValue(key, out int n) ? n : 0));
        public bool Spend(int cost) { if (CaseSettled || cost < 0 || cost > Remaining) return false; Remaining -= cost; CaseSpent += cost; return true; }
        public void Learn(string key) { history[key] = history.TryGetValue(key, out int n) ? Math.Min(4,n+1) : 1; }
    }
}
