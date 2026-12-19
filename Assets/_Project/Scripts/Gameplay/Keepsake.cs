namespace CampusLockdown
{
    /// <summary>An optional old photograph. It takes no inventory slot; the ending counts them.</summary>
    public class Keepsake : Interactable
    {
        public const string Prefix = "photo:";
        public const int Total = 3;   // five once the offices and library are in

        public string line = "";

        public override string Prompt => "Look at the photo";
        public override bool Available => !Run.Flag(Prefix + name);

        void Start()
        {
            if (!Available) gameObject.SetActive(false);
        }

        public override void Interact(PlayerController player)
        {
            Run.Set(Prefix + name);
            Sfx.Play("pickup");
            Say($"{line}\n(Memory photo {Run.Count(Prefix)} of {Total})");
            gameObject.SetActive(false);
        }
    }
}
