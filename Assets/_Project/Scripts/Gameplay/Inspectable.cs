using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Something to look at; Majid comments on it.</summary>
    public class Inspectable : Interactable
    {
        public string label = "Inspect";
        [TextArea] public string line = "";

        public override string Prompt => label;

        public override void Interact(PlayerController player)
        {
            if (Hud.Instance) Hud.Instance.Say(line);
        }
    }
}
