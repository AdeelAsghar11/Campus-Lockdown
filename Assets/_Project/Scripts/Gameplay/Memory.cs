using System.Collections;
using System.Linq;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Putting her book back on her table brings back, for a moment, the afternoon Majid first saw her.</summary>
    public class Memory : Interactable
    {
        public ItemDefinition item;          // must be held; it stays on the table. None: just remember
        public GameObject book;              // appears when it is put down
        public GameObject visitor;           // her, away until then
        public GameObject reveal;            // what is left behind afterwards
        public string flag = "memory";
        public float secondsPerLine = 4f;      // four lines: one pass of the love theme
        [TextArea] public string[] lines =
        {
            "She was sitting right here, by the window...",
            "I came in to return a book and forgot which one.",
            "She looked up once. I have remembered it ever since.",
            "...The night again. Something is lying on her table.",
        };
        public Color warm = new(0.62f, 0.46f, 0.32f);

        public bool Playing { get; private set; }

        public override string Prompt => item != null ? "Put the book on her table" : "Sit and remember";
        public override bool Available => !Playing && !Run.Flag(flag);

        void Start()
        {
            bool done = Run.Flag(flag);
            visitor.SetActive(false);
            if (book) book.SetActive(done);
            if (reveal) reveal.SetActive(done);
        }

        public override void Interact(PlayerController player)
        {
            if (item != null)
            {
                if (Run.Selected != item.name)
                {
                    Sfx.Play("wrong");
                    Say(Run.Has(item.name) ? "I need the book in my hand." : "Her table. Something belongs here.");
                    return;
                }
                Run.Remove(item.name);
            }
            Remember();
            StartCoroutine(Relive(player));
        }

        IEnumerator Relive(PlayerController player)
        {
            Playing = true;
            PlayerController.Locked = true;
            if (book) book.SetActive(true);

            // the guard and anything that calls him hold still while Majid is somewhere else
            var guards = FindObjectsByType<GuardAI>().Where(g => g.enabled).ToArray();
            foreach (var guard in guards)
            {
                guard.ResetPatrol();
                guard.enabled = false;
            }

            Color ambient = RenderSettings.ambientLight, fog = RenderSettings.fogColor;
            var lamp = new GameObject("Afternoon").AddComponent<Light>();
            lamp.transform.position = visitor.transform.position + Vector3.up * 2.2f;
            lamp.type = LightType.Point;
            lamp.color = new Color(1f, 0.78f, 0.5f);
            lamp.range = 8f;

            visitor.SetActive(true);
            if (player.view)
            {
                var towards = visitor.transform.position - player.transform.position;
                player.view.yaw = Mathf.Atan2(towards.x, towards.z) * Mathf.Rad2Deg;
                player.view.pitch = 14f;
            }
            Sfx.Music("none");
            var theme = Themes.Play(gameObject, Themes.Love, 0f);

            void Tint(float amount)
            {
                RenderSettings.ambientLight = Color.Lerp(ambient, warm, amount);
                RenderSettings.fogColor = Color.Lerp(fog, warm * 0.6f, amount);
                lamp.intensity = amount * 4f;
                theme.volume = amount * 0.65f;
            }

            int line = -1;
            float length = lines.Length * secondsPerLine;
            for (float t = 0f; t < length; t += Time.deltaTime)
            {
                PlayerController.Locked = true;   // a closed pause panel would otherwise let him walk off
                Tint(Mathf.Clamp01(Mathf.Min(t, length - t) / 1.2f));
                if ((int)(t / secondsPerLine) != line) Say(lines[line = (int)(t / secondsPerLine)]);
                yield return null;
            }

            Tint(0f);
            Destroy(lamp.gameObject);
            Destroy(theme);
            visitor.SetActive(false);
            foreach (var guard in guards) guard.enabled = true;
            Sfx.Music("ambient");
            Run.Set(flag);
            if (reveal) reveal.SetActive(true);
            Playing = false;
            if (Game.Instance.Running && !(Hud.Instance && Hud.Instance.Panels.IsOpen)) PlayerController.Locked = false;
        }
    }
}
