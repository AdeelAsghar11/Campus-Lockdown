using UnityEngine;

namespace CampusLockdown
{
    /// <summary>A door that may need a held key or an earlier step. Its own collider is the reach area.</summary>
    public class Door : Interactable
    {
        public ItemDefinition key;          // must be held; it is used up
        public string requiresFlag = "";
        public string openFlag = "door";    // unique per door
        public Transform leaf;              // pivot at the hinge
        public float openAngle = 90f;
        public string lockedLine = "It's locked.";

        bool open;

        public override string Prompt => "Open door";
        public override bool Available => !open;

        void Start()
        {
            if (Run.Flag(openFlag)) Swing();
        }

        public override void Interact(PlayerController player)
        {
            if (requiresFlag != "" && !Run.Flag(requiresFlag))
            {
                Say(lockedLine);
                return;
            }
            if (key != null)
            {
                if (Run.Selected != key.name)
                {
                    Say(Run.Has(key.name) ? "I need the key in my hand." : lockedLine);
                    return;
                }
                Run.Remove(key.name);
            }
            Run.Set(openFlag);
            Swing();
        }

        void Swing()
        {
            open = true;
            leaf.localRotation *= Quaternion.Euler(0f, openAngle, 0f);
        }
    }
}
