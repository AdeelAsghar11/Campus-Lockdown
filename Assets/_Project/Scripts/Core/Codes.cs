using System;

namespace CampusLockdown
{
    /// <summary>This run's numbers. The same seed gives the same codes, so they survive a level reload.</summary>
    public class Codes
    {
        public int Room { get; }                 // corridor: the door plate
        public int Date { get; }                 // the submission poster
        public int Locker { get; }               // the circled locker
        public string Corridor => $"{Room}{Date}{Locker}";
        public int[] UsbOrder { get; }           // lab: which drive goes first, second, third
        public int Course { get; }               // offices: the timetable's course number opens the drawer
        public int Shelf { get; }                // library: which of the four shelves has her book

        public Codes(int seed)
        {
            var random = new Random(seed);
            Room = random.Next(1, 10);
            Date = random.Next(10, 29);
            Locker = random.Next(7, 10);         // the one-digit lockers in the corridor
            UsbOrder = new[] { 0, 1, 2 };
            for (int i = UsbOrder.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (UsbOrder[i], UsbOrder[j]) = (UsbOrder[j], UsbOrder[i]);
            }
            Course = random.Next(100, 1000);
            Shelf = random.Next(4);
        }
    }
}
