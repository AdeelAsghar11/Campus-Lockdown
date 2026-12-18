using UnityEngine;

namespace CampusLockdown
{
    /// <summary>A place to crouch where the guard cannot see the player.</summary>
    public class HidingSpot : Interactable
    {
        public Transform hidePoint;
        public string label = "Hide";
        bool occupied;

        public override string Prompt => occupied ? "Leave hiding spot" : label;

        public override void Interact(PlayerController player)
        {
            occupied = !player.Hidden;
            if (occupied) player.Hide(this);
            else player.Unhide();
        }
    }
}
