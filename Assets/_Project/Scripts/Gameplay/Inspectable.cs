using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Something to look at: Majid comments on it, or a close-up opens.</summary>
    public class Inspectable : Interactable
    {
        public string label = "Inspect";
        [TextArea] public string line = "";
        [TextArea] public string details = "";   // filled in: shown in the close-up panel instead of 'line'
        public string setsFlag = "";

        public override string Prompt => label;

        public override void Interact(PlayerController player)
        {
            if (setsFlag != "") Run.Set(setsFlag);
            Remember();
            if (details == "") Say(line);
            else if (Hud.Instance) Hud.Instance.Panels.Inspect(label, details);
        }
    }
}
