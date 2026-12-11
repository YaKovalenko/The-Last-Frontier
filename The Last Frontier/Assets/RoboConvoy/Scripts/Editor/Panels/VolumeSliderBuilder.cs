using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiLayout;

namespace RoboConvoy.Editor
{
    internal static class VolumeSliderBuilder
    {
        public static Slider Build(RectTransform screen)
        {
            var slider = AddRect("MasterVolumeSlider", screen, stretch: false);
            PlaceRef(slider, 330, 1235, 880, 1295);
            SetKitSliced(AddImage("Track", slider, Color.white, stretch: true).GetComponent<Image>(), "slider_track.png", 550f);
            var fill = AddFill(slider);
            var handle = AddHandle(slider);
            return CreateSlider(slider, fill, handle);
        }

        private static RectTransform AddFill(RectTransform slider)
        {
            var area = AddInsetArea("Fill Area", slider, new Vector2(6, 6));
            var fill = AddImage("Fill", area, Color.white, stretch: true);
            var image = fill.GetComponent<Image>();
            image.sprite = Kit("slider_fill.png");
            image.raycastTarget = false;
            MakeHorizontalFill(image);
            return fill;
        }

        private static RectTransform AddHandle(RectTransform slider)
        {
            var area = AddInsetArea("Handle Slide Area", slider, new Vector2(30, 0));
            var handle = AddImage("Handle", area, Color.white, stretch: false);
            var image = handle.GetComponent<Image>();
            image.sprite = Kit("slider_knob.png");
            image.preserveAspect = true;
            handle.sizeDelta = new Vector2(92, 92);
            return handle;
        }

        private static RectTransform AddInsetArea(string name, RectTransform parent, Vector2 inset)
        {
            var area = AddRect(name, parent, stretch: true);
            area.offsetMin = inset;
            area.offsetMax = -inset;
            return area;
        }

        private static Slider CreateSlider(RectTransform slider, RectTransform fill, RectTransform handle)
        {
            var comp = slider.gameObject.AddComponent<Slider>();
            UiSound.Add(slider.gameObject);
            comp.fillRect = fill;
            comp.handleRect = handle;
            comp.targetGraphic = handle.GetComponent<Image>();
            (comp.minValue, comp.maxValue) = (0f, 1f);
            comp.value = SettingsService.DefaultMasterVolume;
            return comp;
        }
    }
}
