namespace CampusLockdown
{
    /// <summary>Stands in for the guard in the test room: two pulls and you are caught.</summary>
    public class TestAlarm : Interactable
    {
        public override string Prompt => "Trip the test alarm";

        public override void Interact(PlayerController player)
        {
            Hud.Instance.Alert += 0.5f;
            if (Hud.Instance.Alert >= 1f) Game.Instance.Caught();
        }
    }
}
