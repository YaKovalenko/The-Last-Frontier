using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class UiButtons
    {
        private const float IconGap = 24f;

        public static Button AddPicButton(string name, Transform parent, string art, float x0, float y0, float x1, float y1)
        {
            var rt = AddPic(name, parent, art, x0, y0, x1, y1);
            var img = rt.GetComponent<Image>();
            img.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            SetPressedState(button, art);
            UiSound.Add(rt.gameObject, art.StartsWith("btn_play") ? "ui_play" : "ui_click");
            rt.gameObject.AddComponent<PressScale>();
            return button;
        }

        public static Button AddLabeledButton(string name, Transform parent, string art, float x0, float y0, float x1, float y1,
            string label, float textSize, Color textColor, Color outline, string icon = null, Color? iconTint = null)
        {
            var button = AddPicButton(name, parent, art, x0, y0, x1, y1);
            var rt = (RectTransform)button.transform;
            var box = Rect.MinMaxRect(x0, y0, x1, y1);
            var caption = new Caption(label, textSize, textColor, outline);
            if (string.IsNullOrEmpty(label)) { if (icon != null) AddCentredIcon(rt, icon, box, iconTint ?? Cream); }
            else if (icon == null) AddCentredLabel(rt, caption, box);
            else AddIconAndLabel(rt, icon, iconTint ?? Cream, caption, box);
            return button;
        }

        public static Button AddSquareButton(string name, Transform parent, float x0, float y0, float x1, float y1, string icon, string caption)
        {
            var button = AddPicButton(name, parent, "btn_square_blue.png", x0, y0, x1, y1);
            var rt = (RectTransform)button.transform;
            float w = x1 - x0, h = y1 - y0;
            AddIcon("Icon", rt, icon, x0 + w * 0.3f, y0 + h * 0.14f, x1 - w * 0.3f, y0 + h * 0.58f, Cream);
            AddRefText("Label", rt, caption, 46, Color.white, x0 + w * 0.08f, y0 + h * 0.6f, x1 - w * 0.08f, y0 + h * 0.84f, Ink, 0.32f);
            return button;
        }

        public static Toggle AddKitToggle(string name, Transform parent, float x0, float y0, float x1, float y1)
        {
            var off = AddPic(name, parent, "toggle_off.png", x0, y0, x1, y1);
            var offImage = off.GetComponent<Image>();
            offImage.raycastTarget = true;
            var toggle = off.gameObject.AddComponent<Toggle>();
            ConfigureToggle(toggle, offImage, AddToggleKnob(off));
            UiSound.Add(off.gameObject);
            off.gameObject.AddComponent<PressScale>();
            return toggle;
        }

        public static void SetClickSound(Component button, string id) => SetString(button.GetComponent<UiSound>(), "click", id);

        private static void SetPressedState(Button button, string art)
        {
            var pressed = LoadSprite(KitArt + art.Replace(".png", "_pressed.png"));
            if (pressed != null)
            {
                button.transition = Selectable.Transition.SpriteSwap;
                button.spriteState = new SpriteState { pressedSprite = pressed, highlightedSprite = null };
                return;
            }
            var colors = button.colors;
            (colors.pressedColor, colors.disabledColor) = (new Color(0.82f, 0.82f, 0.82f), Color.white);
            button.colors = colors;
        }

        private static void AddCentredIcon(RectTransform rt, string icon, Rect box, Color tint)
        {
            var s = Mathf.Min(box.width, box.height) * 0.6f;
            var c = box.center;
            AddIcon("Icon", rt, icon, c.x - s * 0.5f, c.y - s * 0.55f, c.x + s * 0.5f, c.y + s * 0.45f, tint);
        }

        private static void AddCentredLabel(RectTransform rt, Caption caption, Rect box)
        {
            var inset = box.width * 0.1f;
            AddCaption(rt, caption, box.xMin + inset, box.xMax - inset, box.center.y);
        }

        private static void AddIconAndLabel(RectTransform rt, string icon, Color tint, Caption caption, Rect box)
        {
            var cy = box.center.y;
            var iconSize = caption.Size * 1.3f;
            var labelWidth = caption.Text.Length * caption.Size * 0.56f;
            var left = box.center.x - (iconSize + IconGap + labelWidth) * 0.5f;
            AddIcon("Icon", rt, icon, left, cy - iconSize * 0.55f, left + iconSize, cy + iconSize * 0.45f, tint);
            var textLeft = left + iconSize + IconGap;
            AddCaption(rt, caption, textLeft, textLeft + labelWidth, cy);
        }

        private static void AddCaption(RectTransform rt, Caption caption, float x0, float x1, float cy) =>
            AddRefText("Label", rt, caption.Text, caption.Size, caption.Color, x0, cy - caption.Size * 0.62f, x1,
                cy + caption.Size * 0.55f, caption.Outline, 0.32f);

        private static Image AddToggleKnob(RectTransform off)
        {
            var img = AddImage("On", off, Color.white, stretch: true).GetComponent<Image>();
            img.sprite = Kit("toggle_on.png");
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        private static void ConfigureToggle(Toggle toggle, Image background, Image knob)
        {
            toggle.targetGraphic = background;
            toggle.graphic = knob;
            toggle.toggleTransition = Toggle.ToggleTransition.None;
            toggle.isOn = true;
        }

        private readonly struct Caption
        {
            public readonly string Text;
            public readonly float Size;
            public readonly Color Color;
            public readonly Color Outline;

            public Caption(string text, float size, Color color, Color outline)
            {
                Text = text;
                Size = size;
                Color = color;
                Outline = outline;
            }
        }
    }
}
