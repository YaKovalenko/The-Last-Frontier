using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// Tracks one aiming pointer: the first touch that did not start over UI (mouse fallback for Editor/WebGL).
    /// Other fingers are ignored. Reset() drops the hold; a new press is required afterwards.
    /// Polled explicitly by GameplayCoordinator, not from Update.
    /// </summary>
    public sealed class TurretInput : IInitializable, IDisposable
    {
        private const int MousePointerId = -1;
        private const int NoPointer = int.MinValue;

        private readonly List<RaycastResult> _uiHits = new List<RaycastResult>(8);
        private PointerEventData _pointerData;
        private EventSystem _pointerDataOwner;
        private int _pointerId = NoPointer;

        public bool IsHeld => _pointerId != NoPointer;
        public Vector2 ScreenPosition { get; private set; }

        public void Initialize() => Application.focusChanged += OnFocusChanged;
        public void Dispose() => Application.focusChanged -= OnFocusChanged;

        public void Reset() => _pointerId = NoPointer;

        public void Poll()
        {
            var touchscreen = Touchscreen.current;
            if (touchscreen != null && PollTouch(touchscreen)) return;
            PollMouse();
        }

        /// <summary>Returns true if touch input owns this frame (any touch activity).</summary>
        private bool PollTouch(Touchscreen screen)
        {
            var anyActive = false;

            if (_pointerId != NoPointer && _pointerId != MousePointerId)
            {
                var tracked = Find(screen, _pointerId);
                if (tracked == null || !tracked.press.isPressed) _pointerId = NoPointer;
                else ScreenPosition = tracked.position.ReadValue();
                return true;
            }

            foreach (var touch in screen.touches)
            {
                if (!touch.press.isPressed) continue;
                anyActive = true;
                if (_pointerId != NoPointer || !touch.press.wasPressedThisFrame) continue;

                var pos = touch.position.ReadValue();
                if (IsOverUi(pos)) continue;
                _pointerId = touch.touchId.ReadValue();
                ScreenPosition = pos;
            }

            return anyActive || _pointerId != NoPointer;
        }

        private void PollMouse()
        {
            var mouse = Mouse.current;
            if (mouse == null) { _pointerId = NoPointer; return; }

            var pos = mouse.position.ReadValue();
            if (_pointerId == MousePointerId)
            {
                if (!mouse.leftButton.isPressed) _pointerId = NoPointer;
                else ScreenPosition = pos;
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame && !IsOverUi(pos))
            {
                _pointerId = MousePointerId;
                ScreenPosition = pos;
            }
        }

        private static TouchControl Find(Touchscreen screen, int id)
        {
            foreach (var t in screen.touches)
                if (t.press.isPressed && t.touchId.ReadValue() == id) return t;
            return null;
        }

        private bool IsOverUi(Vector2 screenPos)
        {
            var es = EventSystem.current;
            if (es == null) return false;
            if (_pointerData == null || _pointerDataOwner != es)
            {
                _pointerData = new PointerEventData(es);
                _pointerDataOwner = es;
            }
            _pointerData.position = screenPos;
            _uiHits.Clear();
            es.RaycastAll(_pointerData, _uiHits);
            return _uiHits.Count > 0;
        }

        private void OnFocusChanged(bool focused)
        {
            if (!focused) Reset();
        }
    }
}
