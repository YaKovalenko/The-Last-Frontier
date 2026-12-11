using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiLayout;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class UpgradeBarBuilder
    {
        private const string CardPrefab = "UpgradeCard";
        private const float CardWidth = 196, CardHeight = 241, CardStep = 234, FirstCardX = 208, CardY = 1660;
        private static readonly Color CostColor = new Color(1f, 0.85f, 0.3f);

        private static readonly (UpgradeKind kind, string icon)[] Cards =
        {
            (UpgradeKind.Cannon, "upgrade_icon_cannon.png"),
            (UpgradeKind.Rocket, "upgrade_icon_rocket.png"),
            (UpgradeKind.Tesla, "upgrade_icon_tesla.png"),
        };

        public static UpgradeCardView[] Build(RectTransform canvas)
        {
            var bar = AddRect("UpgradeBar", canvas, stretch: true);
            AddArt("Panel", bar, HudArt + "upgrade_bar_panel.png", 16, 1636, 1064, 1908);
            var views = new UpgradeCardView[Cards.Length];
            views[0] = ScenePrefabs.Save(AddCard(bar, Cards[0].kind, Cards[0].icon, CardBox(0)));
            views[0].name = Cards[0].kind + "Card";
            for (var i = 1; i < Cards.Length; i++) views[i] = SpawnCard(bar, i);
            return views;
        }

        private static Rect CardBox(int i) =>
            Rect.MinMaxRect(FirstCardX + i * CardStep, CardY, FirstCardX + i * CardStep + CardWidth, CardY + CardHeight);

        private static UpgradeCardView SpawnCard(RectTransform bar, int index)
        {
            var card = ScenePrefabs.Spawn<UpgradeCardView>(CardPrefab, bar);
            var box = CardBox(index);
            card.name = Cards[index].kind + "Card";
            PlaceRef((RectTransform)card.transform, box.xMin, box.yMin, box.xMax, box.yMax);
            card.transform.Find("Icon").GetComponent<Image>().sprite = LoadSprite(HudArt + Cards[index].icon);
            SetEnum(card, "kind", (int)Cards[index].kind);
            return card;
        }

        private static UpgradeCardView AddCard(RectTransform bar, UpgradeKind kind, string icon, Rect box)
        {
            var rt = AddRect(CardPrefab, bar, stretch: false);
            PlaceRef(rt, box.xMin, box.yMin, box.xMax, box.yMax);
            var glow = AddArt("Ready", rt, HudArt + "upgrade_card_ready.png", box.xMin - 8, box.yMin - 8, box.xMax + 8, box.yMax + 8);
            var frame = AddFrame(rt);
            var button = AddButton(rt, frame);
            var (level, cost) = AddContent(rt, icon, box);
            var card = rt.gameObject.AddComponent<UpgradeCardView>();
            SetRefs(card, ("button", button), ("levelLabel", level), ("costLabel", cost), ("highlight", glow.gameObject));
            Configure(card, kind, frame);
            return card;
        }

        private static Image AddFrame(RectTransform rt)
        {
            var frame = rt.gameObject.AddComponent<Image>();
            frame.sprite = LoadSprite(HudArt + "upgrade_card.png");
            frame.preserveAspect = true;
            return frame;
        }

        private static Button AddButton(RectTransform rt, Image frame)
        {
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = frame;
            var colors = button.colors;
            colors.disabledColor = Color.white;
            button.colors = colors;
            rt.gameObject.AddComponent<PressScale>();
            UiSound.Add(rt.gameObject, "");
            return button;
        }

        private static (TextMeshProUGUI level, TextMeshProUGUI cost) AddContent(RectTransform rt, string icon, Rect box)
        {
            float x0 = box.xMin, y0 = box.yMin, x1 = box.xMax;
            AddArt("Icon", rt, HudArt + icon, x0 + 34, y0 + 26, x1 - 34, y0 + 140);
            var level = AddRefText("Level", rt, "Lv.1", 28, Cream, x0 + 30, y0 + 118, x1 - 30, y0 + 150, Ink, 0.3f).Tmp();
            AddArt("Coin", rt, HudArt + "icon_coin.png", x0 + 34, y0 + 168, x0 + 70, y0 + 204);
            var cost = AddRefText("Cost", rt, "120", 30, CostColor, x0 + 74, y0 + 166, x1 - 26, y0 + 206, Ink, 0.3f).Tmp();
            return (level, cost);
        }

        private static void Configure(UpgradeCardView card, UpgradeKind kind, Image frame)
        {
            var group = card.gameObject.AddComponent<CanvasGroup>();
            SetRefs(card, ("group", group), ("frame", frame), ("frameNormal", frame.sprite),
                ("frameDisabled", LoadSprite(HudArt + "upgrade_card_disabled.png")));
            SetEnum(card, "kind", (int)kind);
        }
    }
}
