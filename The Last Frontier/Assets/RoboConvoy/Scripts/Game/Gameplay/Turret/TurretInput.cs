using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Zenject;

namespace RoboConvoy
{
    public class TurretInput : IInitializable, IDisposable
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

        private bool PollTouch(Touchscreen screen)
        {
            if (_pointerId != NoPointer && _pointerId != MousePointerId)
            {
                FollowTouch(screen);
                return true;
            }
            return CaptureNewTouches(screen) || _pointerId != NoPointer;
        }

        private bool CaptureNewTouches(Touchscreen screen)
        {
            var anyActive = false;
            foreach (var touch in screen.touches)
            {
                if (!touch.press.isPressed) continue;
                anyActive = true;
                TryCapture(touch);
            }
            return anyActive;
        }

        private void FollowTouch(Touchscreen screen)
        {
            var tracked = Find(screen, _pointerId);
            if (tracked == null || !tracked.press.isPressed) _pointerId = NoPointer;
            else ScreenPosition = tracked.position.ReadValue();
        }

        private void TryCapture(TouchControl touch)
        {
            if (_pointerId != NoPointer || !touch.press.wasPressedThisFrame) return;
            var pos = touch.position.ReadValue();
            if (IsOverUi(pos)) return;
            _pointerId = touch.touchId.ReadValue();
            ScreenPosition = pos;
        }

        private void PollMouse()
        {
            var mouse = Mouse.current;
            if (mouse == null) { _pointerId = NoPointer; return; }

            var pos = mouse.position.ReadValue();
            if (_pointerId == MousePointerId) FollowMouse(mouse, pos);
            else if (mouse.leftButton.wasPressedThisFrame && !IsOverUi(pos)) Capture(MousePointerId, pos);
        }

        private void FollowMouse(Mouse mouse, Vector2 pos)
        {
            if (!mouse.leftButton.isPressed) _pointerId = NoPointer;
            else ScreenPosition = pos;
        }

        private void Capture(int pointerId, Vector2 pos)
        {
            _pointerId = pointerId;
            ScreenPosition = pos;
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
            EnsurePointerData(es);
            _pointerData.position = screenPos;
            _uiHits.Clear();
            es.RaycastAll(_pointerData, _uiHits);
            return _uiHits.Count > 0;
        }

        private void EnsurePointerData(EventSystem es)
        {
            if (_pointerData != null && _pointerDataOwner == es) return;
            _pointerData = new PointerEventData(es);
            _pointerDataOwner = es;
        }

        private void OnFocusChanged(bool focused)
        {
            if (!focused) Reset();
        }
    }
}
