namespace CampusLockdown
{
    /// <summary>A card swipe followed by a number code.</summary>
    public class Keypad : Interactable
    {
        public string code = "0000";
        public ItemDefinition card;              // swiped once, while held
        public string unlockFlag = "unlocked";
        public string lockedLine = "The keypad is dark. It wants an ID card first.";

        string Swiped => "swiped:" + unlockFlag;

        public override string Prompt => "Use keypad";
        public override bool Available => !Run.Flag(unlockFlag);

        public override void Interact(PlayerController player)
        {
            Remember();
            if (card != null && !Run.Flag(Swiped))
            {
                if (Run.Selected != card.name)
                {
                    Sfx.Play("wrong");
                    Say(lockedLine);
                    return;
                }
                Run.Remove(card.name);
                Run.Set(Swiped);
                Sfx.Play("beep");
            }
            if (Hud.Instance) Hud.Instance.Panels.Keypad(this);
        }

        /// <summary>A wrong code costs time.</summary>
        public bool Enter(string entry)
        {
            if (entry != code)
            {
                Game.Instance.Penalize();
                return false;
            }
            Run.Set(unlockFlag);
            Sfx.Play("unlock");
            return true;
        }
    }
}
