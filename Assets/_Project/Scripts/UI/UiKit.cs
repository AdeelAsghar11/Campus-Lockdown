using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>Builds uGUI elements in code, at a 1920x1080 reference size.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class UiKit
    {
        static Font font;
        public static Font Font => font != null ? font : font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static RectTransform Canvas(string name, Transform parent, int order = 0)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;   // nothing overlaps at any window shape
            return (RectTransform)go.transform;
        }

        /// <summary>'anchor' is 0..1 inside the parent and is also the pivot.</summary>
        public static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = offset;
            rect.sizeDelta = size;
            return rect;
        }

        public static void EventSystem(Transform parent)
        {
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            go.transform.SetParent(parent, false);
            go.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        /// <summary>A dark column down the left of the screen; the 3D view stays clear on the right.</summary>
        public static RectTransform Panel(RectTransform parent, string name)
        {
            var go = new GameObject(name, typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.09f, 0.85f);
            var rect = Place((RectTransform)go.transform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(860, 0));
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 1f);
            return rect;
        }

        /// <summary>A dark box in the middle of its parent.</summary>
        public static RectTransform Box(RectTransform parent, Vector2 size)
        {
            var go = new GameObject("Box", typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.09f, 0.94f);
            return Place((RectTransform)go.transform, new Vector2(0.5f, 0.5f), Vector2.zero, size);
        }

        /// <summary>The GameObject is named "Button:name" (the text by default).</summary>
        public static Button Button(RectTransform parent, string text, Vector2 anchor, Vector2 offset, Vector2 size,
            Action click, string name = null, string sound = "click")
        {
            var go = new GameObject("Button:" + (name ?? text), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, anchor, offset, size);
            var button = go.GetComponent<Button>();
            var colours = button.colors;
            colours.normalColor = new Color(0.16f, 0.2f, 0.3f);
            colours.highlightedColor = colours.selectedColor = new Color(0.78f, 0.4f, 0.11f);
            colours.pressedColor = new Color(0.55f, 0.28f, 0.08f);
            button.colors = colours;
            // a new button is white, and would flash while fading to its colour
            go.GetComponent<Image>().CrossFadeColor(colours.normalColor, 0f, true, true);
            button.onClick.AddListener(() =>
            {
                Sfx.Play(sound);
                click();
            });
            Label((RectTransform)go.transform, text, 32, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            return button;
        }

        /// <summary>A "title  &lt; value &gt;" row. Returns the value text; 'step' receives -1 or +1.</summary>
        public static Text Stepper(RectTransform panel, string title, float fromTop, Action<int> step)
        {
            var top = new Vector2(0.5f, 1f);
            Label(panel, title, 28, top, new Vector2(-255, -fromTop), new Vector2(290, 56), TextAnchor.MiddleLeft);
            Button(panel, "<", top, new Vector2(-70, -fromTop), new Vector2(60, 56), () => step(-1), "Previous " + title);
            Button(panel, ">", top, new Vector2(360, -fromTop), new Vector2(60, 56), () => step(1), "Next " + title);
            return Label(panel, "", 28, top, new Vector2(145, -fromTop), new Vector2(360, 56));
        }

        /// <summary>Gives keyboard navigation a starting point.</summary>
        public static void Select(Component control) =>
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(control.gameObject);

        public static Text Label(RectTransform parent, string text, int size, Vector2 anchor, Vector2 offset, Vector2 area,
            TextAnchor align = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("Label", typeof(Text), typeof(Outline));
            go.transform.SetParent(parent, false);
            var label = go.GetComponent<Text>();
            label.font = Font;
            label.fontSize = size;
            label.alignment = align;
            label.text = text;
            label.color = Color.white;
            label.raycastTarget = false;
            go.GetComponent<Outline>().effectColor = new Color(0, 0, 0, 0.8f);
            Place((RectTransform)go.transform, anchor, offset, area);
            return label;
        }
    }
}
