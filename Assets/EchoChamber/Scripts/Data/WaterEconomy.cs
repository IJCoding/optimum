using System;
using System.Collections.Generic;
namespace EchoChamber.Reasoning
{
    public sealed class WaterEconomy
    {
        public const int RetrievalCost = 0;
        public const int CaseAllocation = 20;
        public int CompletedCases { get; private set; }
        public int CaseSpent { get; private set; }
        public bool CaseSettled { get; private set; }
        public int Remaining { get; private set; }
        public int Day { get; private set; } = 1;
        public int DayOpening { get; private set; }
        public int DaySpent { get; private set; }
        public int DayCases { get; private set; }
        public bool DaySettled { get; private set; }
        private readonly Dictionary<string,int> history = new();
        private readonly Dictionary<string,int> daily = new();
        public WaterEconomy(int initial) { Remaining = Math.Max(0, initial); DayOpening = Remaining; }
        public void BeginCase() { if (DaySettled) return; CaseSpent = 0; CaseSettled = false; }
        public bool SettleCase() { if (CaseSettled || DaySettled) return false; CaseSettled = true; Remaining += CaseAllocation; CompletedCases++; DayCases++; return true; }
        public int Cost(string key) => Math.Max(2, 10 - 2 * Math.Min(4, history.TryGetValue(key, out int n) ? n : 0));
        public int Uses(string key) => daily.TryGetValue(key, out int n) ? n : 0;
        public int ProjectedCost(string key) => DaySettled ? Cost(key) : Math.Max(2, Cost(key) - 2 * Uses(key));
        public bool Spend(int cost) { if (CaseSettled || DaySettled || cost < 0 || cost > Remaining) return false; Remaining -= cost; CaseSpent += cost; DaySpent += cost; return true; }
        public void Learn(string key) { if (CaseSettled && !DaySettled) daily[key] = Uses(key) + 1; }
        public bool EndDay()
        {
            if (DaySettled || !CaseSettled || DayCases != 3) return false;
            foreach (var pair in daily) history[pair.Key] = Math.Min(4, (history.TryGetValue(pair.Key, out int n) ? n : 0) + pair.Value);
            DaySettled = true;
            return true;
        }
        public bool BeginDay()
        {
            if (!DaySettled) return false;
            Day++; DayOpening = Remaining; DaySpent = 0; DayCases = 0; daily.Clear(); DaySettled = false; BeginCase(); return true;
        }
    }
}
