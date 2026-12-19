using System;
using System.Collections.Generic;

namespace CampusLockdown
{
    /// <summary>Everything about the current run: clock, inventory and progress flags. No Unity types.</summary>
    public class RunState
    {
        public const int Slots = 6;

        readonly List<string> items = new();
        readonly HashSet<string> flags = new();

        public RunState(float timeLimit) => TimeLeft = timeLimit;

        public float TimeLeft { get; private set; }
        public bool TimeUp => TimeLeft <= 0f;
        public IReadOnlyList<string> Items => items;
        public string Selected { get; private set; }

        public void Spend(float seconds) => TimeLeft = Math.Max(0f, TimeLeft - seconds);

        public bool Has(string item) => items.Contains(item);

        public bool Add(string item)
        {
            if (items.Count >= Slots || Has(item)) return false;
            items.Add(item);
            return true;
        }

        public void Remove(string item)
        {
            if (Selected == item) Selected = null;
            items.Remove(item);
        }

        /// <summary>Selecting the held item again, or an empty slot, puts it away.</summary>
        public void Select(int slot)
        {
            string item = slot >= 0 && slot < items.Count ? items[slot] : null;
            Selected = item == Selected ? null : item;
        }

        /// <summary>Moves the selection along the carried items.</summary>
        public void Cycle(int step)
        {
            if (items.Count == 0) return;
            int index = Selected == null ? (step > 0 ? -1 : 0) : items.IndexOf(Selected);
            Selected = items[((index + step) % items.Count + items.Count) % items.Count];
        }

        public bool Flag(string flag) => flags.Contains(flag);
        public void Set(string flag) => flags.Add(flag);
    }
}
