using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Bottom upgrade bar: refreshes cards from UpgradeService and buys on tap.</summary>
    public sealed class UpgradeBarPresenter : IInitializable, IDisposable
    {
        private readonly UpgradeService _service;
        private readonly UpgradeCardView[] _cards;
        private readonly HapticsService _haptics;

        public UpgradeBarPresenter(UpgradeService service, [Inject(Optional = true)] UpgradeCardView[] cards, HapticsService haptics = null)
        {
            _service = service;
            _cards = cards ?? new UpgradeCardView[0];
            _haptics = haptics;
        }

        public void Initialize()
        {
            foreach (var card in _cards)
            {
                var c = card;
                c.Button.onClick.AddListener(() => Buy(c.Kind));
            }
            _service.Changed += Refresh;
            Refresh();
        }

        public void Dispose()
        {
            _service.Changed -= Refresh;
            foreach (var card in _cards) if (card != null) card.Button.onClick.RemoveAllListeners();
        }

        private void Buy(UpgradeKind kind)
        {
            if (_service.TryBuy(kind)) _haptics?.Play(HapticKind.Light);
        }

        private void Refresh()
        {
            foreach (var card in _cards)
            {
                var k = card.Kind;
                card.Set(_service.Level(k), _service.Cost(k), _service.CanBuy(k), _service.IsMaxed(k), k == UpgradeKind.Repair);
            }
        }
    }
}
