using System.Collections.Generic;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Anything the player can use. Subclasses supply the prompt and the effect.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // OnEnable/OnDisable keep the list right
    public abstract class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> All = new();

        public string note = "";   // the clue it gives, for the notebook

        public virtual string Prompt => "Interact";
        public virtual bool Available => true;
        public abstract void Interact(PlayerController player);

        public Vector3 ClosestPoint(Vector3 from)
        {
            var box = GetComponent<Collider>();
            return box != null && box.enabled ? box.ClosestPoint(from) : transform.position;
        }

        protected virtual void OnEnable() => All.Add(this);
        protected virtual void OnDisable() => All.Remove(this);

        protected static RunState Run => Game.Instance.State;
        protected void Remember() => Run.Note(note);

        protected static void Say(string line)
        {
            if (Hud.Instance) Hud.Instance.Say(line);
        }
    }
}
