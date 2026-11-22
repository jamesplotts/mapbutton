using System;
using UI.Map;
using UI.Windows;
using UnityEngine;

namespace MapButton
{
    // Draws the map symbol in the upper-left corner while the map window is closed, and opens the
    // map when it's clicked.
    internal sealed class Button : MonoBehaviour
    {
        // Size and inset at 1080p; scaled with the screen height.
        private const float Size = 40f, Inset = 10f;
        private const float Idle = 0.5f, Hover = 0.95f;

        private Texture2D _icon;
        private Window _mapWindow;
        private bool _failed;

        private void Awake() => _icon = Icon.Make();

        private void OnDestroy()
        {
            if (_icon != null)
                Destroy(_icon);
        }

        private void OnGUI()
        {
            if (_failed || _icon == null)
                return;
            Window map = MapWindowNow();
            if (map == null || map.IsShown)
                return;
            float scale = Screen.height / 1080f;
            var rect = new Rect(Inset * scale, Inset * scale, Size * scale, Size * scale);
            bool over = rect.Contains(Event.current.mousePosition);
            Color was = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, over ? Hover : Idle);
            GUI.DrawTexture(rect, _icon, ScaleMode.ScaleToFit, true);
            GUI.color = was;
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && over)
            {
                Event.current.Use();
                try
                {
                    MapWindow.Show();
                }
                catch (Exception ex)
                {
                    _failed = true;
                    ModEntry.Log?.Error("MapButton: couldn't open the map: " + ex.Message);
                }
            }
        }

        // The game's map window, once a game is loaded (null on the main menu).
        private Window MapWindowNow()
        {
            if (_mapWindow != null)
                return _mapWindow;
            if (WindowManager.Shared == null || CameraSelector.shared == null)
                return null;
            try
            {
                MapWindow mw = WindowManager.Shared.GetWindow<MapWindow>();
                _mapWindow = mw != null ? mw.GetComponent<Window>() : null;
            }
            catch (Exception)
            {
                _mapWindow = null;
            }
            return _mapWindow;
        }
    }
}
