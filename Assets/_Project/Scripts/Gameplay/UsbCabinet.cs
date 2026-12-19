using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>A cabinet that opens when its drives are plugged in, in the right order.</summary>
    public class UsbCabinet : Interactable
    {
        public ItemDefinition[] order;            // the solution
        public string openFlag = "cabinet_open";
        public Transform leaf;                    // pivot at the hinge
        public float openAngle = 110f;

        public override string Prompt => "Open cabinet";
        public override bool Available => !Run.Flag(openFlag);

        void Start()
        {
            if (Run.Flag(openFlag)) Swing();
        }

        public override void Interact(PlayerController player)
        {
            if (!order.All(drive => Run.Has(drive.name)))
            {
                Sfx.Play("wrong");
                Say($"It has {order.Length} USB ports. I don't have all the drives.");
            }
            else if (Hud.Instance) Hud.Instance.Panels.Usb(this);
        }

        /// <summary>A wrong order costs time.</summary>
        public bool Enter(IReadOnlyList<ItemDefinition> entry)
        {
            if (!entry.SequenceEqual(order))
            {
                Game.Instance.Penalize();
                return false;
            }
            foreach (var drive in order) Run.Remove(drive.name);
            Run.Set(openFlag);
            Sfx.Play("unlock");
            Swing();
            return true;
        }

        void Swing() => leaf.localRotation *= Quaternion.Euler(0f, openAngle, 0f);
    }
}
