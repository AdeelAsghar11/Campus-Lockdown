using UnityEngine;
using UnityEngine.SceneManagement;

namespace CampusLockdown
{
    /// <summary>A trigger that leads to the next level, or to freedom when it has none.</summary>
    [RequireComponent(typeof(Collider))]
    public class ExitZone : MonoBehaviour
    {
        public ItemDefinition required;
        public string missingLine = "I'm not leaving without my laptop.";
        public string nextScene = "";

        void OnTriggerEnter(Collider other)
        {
            var game = Game.Instance;
            if (!game.Running || other.GetComponent<PlayerController>() == null) return;
            if (required != null && !game.State.Has(required.name))
            {
                if (Hud.Instance) Hud.Instance.Say(missingLine);
            }
            else if (nextScene == "") game.Finish(true);
            else SceneManager.LoadScene(nextScene);
        }
    }
}
