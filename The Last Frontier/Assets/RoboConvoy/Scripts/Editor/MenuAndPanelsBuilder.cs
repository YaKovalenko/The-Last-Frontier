using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy.Editor
{
    /// <summary>Main menu decor and gameplay overlay panels (Pause, Result).</summary>
    public static partial class ProjectSetupTool
    {
        private static readonly Color Dim = new Color(0.08f, 0.1f, 0.16f, 0.72f);

        /// <summary>Decorative, non-interactive menu background built from art pack sprites.</summary>
        private static void CreateMenuDecor(RectTransform canvas)
        {
            var decor = AddRect("Decor", canvas, stretch: true);
            AddArt("CliffLeft", decor, "/Environment/Cliffs/cliff.png", new Vector2(0.08f, 0.08f), new Vector2(520, 520));
            AddArt("CliffRight", decor, "/Environment/Cliffs/arch.png", new Vector2(0.92f, 0.12f), new Vector2(480, 480));
            AddArt("Pillar", decor, "/Environment/Cliffs/pillar.png", new Vector2(0.9f, 0.62f), new Vector2(260, 340));
            AddArt("Reactor", decor, "/Reactor/active.png", new Vector2(0.5f, 0.56f), new Vector2(300, 300));
            for (var i = 0; i < 4; i++)
            {
                var kind = i == 2 ? "WeakPoint" : "Standard";
                AddArt("Robot" + i, decor, $"/Convoy/{kind}/{kind}_12.png", new Vector2(0.18f + i * 0.17f, 0.13f), new Vector2(220, 220));
            }
        }

        private static RectTransform AddArt(string name, Transform parent, string artPath, Vector2 anchor, Vector2 size)
        {
            var rt = AddRect(name, parent, stretch: false);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + artPath);
            img.preserveAspect = true;
            img.raycastTarget = false;
            Place(rt, anchor, size);
            return rt;
        }

        private static RectTransform AddOverlay(string name, RectTransform canvas)
        {
            var overlay = AddImage(name, canvas, Dim, stretch: true); // blocks gameplay input underneath
            return overlay;
        }

        private static PauseView CreatePausePanel(RectTransform canvas)
        {
            var overlay = AddOverlay("PausePanel", canvas);
            var panel = AddImage("Panel", overlay, Color.white, stretch: false, sprite: "Panels/panel_medium.png");
            Place(panel, new Vector2(0.5f, 0.5f), new Vector2(820, 1080));

            var title = AddText("Title", panel, "PAUSED", 90, Navy);
            Place(title, new Vector2(0.5f, 0.86f), new Vector2(700, 140));

            var resume = AddButton("ResumeButton", panel, "RESUME", "Buttons/primary.png", new Vector2(560, 170), 64);
            Place(resume.transform, new Vector2(0.5f, 0.64f), new Vector2(560, 170));
            var restart = AddButton("RestartButton", panel, "RESTART", "Buttons/secondary.png", new Vector2(520, 140), 52);
            Place(restart.transform, new Vector2(0.5f, 0.46f), new Vector2(520, 140));
            var settings = AddButton("SettingsButton", panel, "SETTINGS", "Buttons/secondary.png", new Vector2(520, 140), 52);
            Place(settings.transform, new Vector2(0.5f, 0.31f), new Vector2(520, 140));
            var home = AddButton("HomeButton", panel, "HOME", "Buttons/secondary.png", new Vector2(520, 140), 52);
            Place(home.transform, new Vector2(0.5f, 0.16f), new Vector2(520, 140));

            var view = overlay.gameObject.AddComponent<PauseView>();
            SetRefs(view, ("resume", resume), ("restart", restart), ("settings", settings), ("home", home));
            overlay.gameObject.SetActive(false);
            return view;
        }

        private static ResultView CreateResultPanel(RectTransform canvas)
        {
            var overlay = AddOverlay("ResultPanel", canvas);
            var panel = AddImage("Panel", overlay, Color.white, stretch: false, sprite: "Panels/panel_large.png");
            Place(panel, new Vector2(0.5f, 0.5f), new Vector2(880, 1240));

            var badge = AddImage("Badge", panel, Color.white, stretch: false, sprite: "Markers/victory_badge.png");
            Place(badge, new Vector2(0.5f, 0.82f), new Vector2(360, 360));
            var badgeImage = badge.GetComponent<Image>();
            badgeImage.preserveAspect = true;
            badgeImage.raycastTarget = false;

            var title = AddText("Title", panel, "VICTORY!", 110, Color.white);
            Place(title, new Vector2(0.5f, 0.6f), new Vector2(800, 160));
            var titleText = title.GetComponent<TextMeshProUGUI>();
            titleText.outlineWidth = 0.2f;
            titleText.outlineColor = Navy;

            var subtitle = AddText("Subtitle", panel, "Reactor secured", 52, Navy);
            Place(subtitle, new Vector2(0.5f, 0.5f), new Vector2(760, 90));
            var destroyed = AddText("Destroyed", panel, "Destroyed 8/8", 48, Navy);
            Place(destroyed, new Vector2(0.5f, 0.42f), new Vector2(760, 90));

            var primary = AddButton("PrimaryButton", panel, "PLAY AGAIN", "Buttons/primary.png", new Vector2(600, 180), 64);
            Place(primary.transform, new Vector2(0.5f, 0.25f), new Vector2(600, 180));
            var home = AddButton("HomeButton", panel, "HOME", "Buttons/secondary.png", new Vector2(480, 140), 52);
            Place(home.transform, new Vector2(0.5f, 0.1f), new Vector2(480, 140));

            var view = overlay.gameObject.AddComponent<ResultView>();
            SetRefs(view,
                ("title", titleText),
                ("subtitle", subtitle.GetComponent<TextMeshProUGUI>()),
                ("destroyed", destroyed.GetComponent<TextMeshProUGUI>()),
                ("badge", badgeImage),
                ("primary", primary),
                ("primaryLabel", primary.GetComponentInChildren<TextMeshProUGUI>()),
                ("home", home),
                ("popTarget", panel),
                ("victoryBadge", LoadSprite("Markers/victory_badge.png")),
                ("defeatBadge", LoadSprite("Markers/defeat_badge.png")));
            overlay.gameObject.SetActive(false);
            return view;
        }
    }
}
