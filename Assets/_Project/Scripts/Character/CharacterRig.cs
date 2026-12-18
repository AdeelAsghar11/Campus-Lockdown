using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Named garment slots and accessory attachment points of one humanoid.</summary>
    public class CharacterRig : MonoBehaviour
    {
        public SkinnedMeshRenderer[] slots;   // each renderer's GameObject name is the slot name
        public Transform[] attachPoints;      // named "Attach_<point>"

        public SkinnedMeshRenderer Slot(string name)
        {
            foreach (var slot in slots)
                if (slot.name == name) return slot;
            return null;
        }

        public Transform AttachPoint(string name)
        {
            foreach (var point in attachPoints)
                if (point.name == "Attach_" + name) return point;
            return null;
        }
    }
}
