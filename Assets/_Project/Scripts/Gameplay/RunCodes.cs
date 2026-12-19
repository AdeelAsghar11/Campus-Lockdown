using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Writes this run's codes onto a level's signs, clues and locks. Sign names: ARCHITECTURE.md.</summary>
    public class RunCodes : MonoBehaviour
    {
        [Header("Corridor")]
        public Keypad keypad;
        public Inspectable poster, locker;
        public Door door;

        [Header("Offices")]
        public Keypad drawer;
        public Inspectable timetable;

        [Header("Library")]
        public Pickup book;
        public Inspectable[] shelves;       // the four places; the book takes the place of one

        [Header("Lab")]
        public UsbCabinet cabinet;
        public Inspectable monitor;

        const int MarkedLocker = 9;   // the locker the environment circles; its number changes

        void Start()
        {
            var codes = Game.Instance.State.Codes;
            var signs = FindObjectsByType<TextMesh>();
            if (keypad != null) Corridor(codes, signs);
            if (cabinet != null) Lab(codes, signs);
            if (drawer != null) Offices(codes, signs);
            if (book != null) Library(codes);
        }

        void Corridor(Codes codes, TextMesh[] signs)
        {
            keypad.code = codes.Corridor;
            keypad.note = "Keypad label: ROOM, DATE, LOCKER.";

            var plate = signs.Single(s => s.name == "Room Number");
            plate.text = Regex.Replace(plate.text, @"\d+$", codes.Room.ToString());
            door.lockedLine = $"\"ROOM {codes.Room}\". Locked. The keypad beside it controls the door.";
            door.note = $"The door plate says ROOM {codes.Room}.";

            signs.Single(s => s.name == "Poster Date").text = $"{codes.Date}\nDECEMBER";
            poster.line = $"Project submission: {codes.Date} December. That's tomorrow.";
            poster.note = $"Poster: submission on {codes.Date} December.";

            TextMesh Number(int which) => signs.Single(s => s.name == "Number" && s.transform.parent.name == "Locker " + which);
            var marked = Number(MarkedLocker);
            if (codes.Locker != MarkedLocker) Number(codes.Locker).text = MarkedLocker.ToString();
            marked.text = codes.Locker.ToString();
            locker.line = $"Locker {codes.Locker}. Someone has circled the number.";
            locker.note = $"The circled locker is number {codes.Locker}.";
        }

        void Offices(Codes codes, TextMesh[] signs)
        {
            drawer.code = codes.Course.ToString();
            signs.Single(s => s.name == "Course Code").text = "CSC " + codes.Course;
            timetable.line = $"Faculty timetable. This term's course is CSC {codes.Course}.";
            timetable.note = $"Timetable: the course is CSC {codes.Course}.";
        }

        void Library(Codes codes)
        {
            var spot = shelves[codes.Shelf];
            book.transform.position = spot.transform.position;
            spot.gameObject.SetActive(false);
        }

        void Lab(Codes codes, TextMesh[] signs)
        {
            var drives = codes.UsbOrder.Select(i => cabinet.order[i]).ToArray();
            cabinet.order = drives;
            string order = string.Join("  >  ", drives.Select(d => d.title.Split(' ')[0]));
            monitor.details = "USB RECOVERY ORDER\n\n" + order;
            monitor.note = "USB order: " + order.Replace(">", "then") + ".";

            // the screen on the wall: under each step number, the colour that goes there
            var names = signs.Where(s => s.name == "Sequence Color").ToArray();
            foreach (var number in signs.Where(s => s.name == "Sequence Number"))
            {
                var drive = drives[int.Parse(number.text) - 1];
                number.color = drive.colour;
                names.OrderBy(n => Vector3.Distance(n.transform.position, number.transform.position)).First().text =
                    drive.title.Split(' ')[0].ToUpperInvariant();
            }
        }
    }
}
