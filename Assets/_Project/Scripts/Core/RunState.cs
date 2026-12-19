using System;
using System.Collections.Generic;

namespace CampusLockdown
{
    /// <summary>Everything about the current run: clock, chances, hints, inventory and progress flags. No Unity types.</summary>
    public class RunState
    {
        public const int Slots = 6;

        readonly List<string> items = new(), savedItems = new();
        readonly HashSet<string> flags = new(), savedFlags = new(), boughtHints = new();

        readonly List<string> notes = new();

        public RunState(float timeLimit, int chances = 3, int hints = 3, int seed = 0)
        {
            Codes = new Codes(seed);
            TimeLeft = timeLimit;
            Chances = chances;
            Hints = hints;
        }

        public Codes Codes { get; }
        /// <summary>Clues written down so far. Being caught does not make Majid forget them.</summary>
        public IReadOnlyList<string> Notes => notes;
        public float TimeLeft { get; private set; }
        public bool TimeUp => TimeLeft <= 0f;
        public int Chances { get; private set; }
        public int Hints { get; private set; }
        public IReadOnlyList<string> Items => items;
        public string Selected { get; private set; }

        public void Spend(float seconds) => TimeLeft = Math.Max(0f, TimeLeft - seconds);

        /// <summary>Pays for a hint once; reading the same one again is free. False when none are left.</summary>
        public bool BuyHint(string hint, float cost)
        {
            if (boughtHints.Contains(hint)) return true;
            if (Hints <= 0) return false;
            Hints--;
            boughtHints.Add(hint);
            Spend(cost);
            return true;
        }

        /// <summary>Remembers inventory and progress; taken on entering a level.</summary>
        public void Checkpoint()
        {
            savedItems.Clear();
            savedItems.AddRange(items);
            savedFlags.Clear();
            savedFlags.UnionWith(flags);
        }

        /// <summary>Being caught. While a chance remains, goes back to the checkpoint; the clock does not.</summary>
        public bool LoseChance()
        {
            Chances = Math.Max(0, Chances - 1);
            if (Chances == 0) return false;
            items.Clear();
            items.AddRange(savedItems);
            flags.Clear();
            flags.UnionWith(savedFlags);
            Selected = null;
            return true;
        }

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

        public void Note(string clue)
        {
            if (!string.IsNullOrEmpty(clue) && !notes.Contains(clue)) notes.Add(clue);
        }

        public int Count(string prefix)
        {
            int count = 0;
            foreach (var flag in flags)
                if (flag.StartsWith(prefix, StringComparison.Ordinal)) count++;
            return count;
        }

        public bool Flag(string flag) => flags.Contains(flag);
        public void Set(string flag) => flags.Add(flag);
    }
}
