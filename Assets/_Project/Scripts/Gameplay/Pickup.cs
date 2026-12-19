using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Puts an item in the inventory: a loose object, or a search of a container.</summary>
    public class Pickup : Interactable
    {
        public ItemDefinition item;
        public string label = "";          // "Take <item>" when empty
        public string requiresFlag = "";
        public string takenLine = "";      // "Got the <item>." when empty
        public GameObject visual;          // hidden once taken; leave empty for containers
        [TextArea] public string screen = "";   // opened as a close-up once taken, like a message

        string Taken => "took:" + item.name;

        public override string Prompt => label != "" ? label : "Take " + item.title;
        public override bool Available => !Run.Flag(Taken) && (requiresFlag == "" || Run.Flag(requiresFlag));

        void Start()
        {
            if (visual && Run.Flag(Taken)) visual.SetActive(false);
        }

        public override void Interact(PlayerController player)
        {
            if (!Run.Add(item.name))
            {
                Sfx.Play("wrong");
                Say("My pockets are full.");
                return;
            }
            Run.Set(Taken);
            Remember();
            Sfx.Play("pickup");
            if (visual) visual.SetActive(false);
            Say(takenLine != "" ? takenLine : "Got the " + item.title + ".");
            if (screen != "" && Hud.Instance) Hud.Instance.Panels.Inspect(item.title, screen);
        }
    }
}
