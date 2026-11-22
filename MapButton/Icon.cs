using UnityEngine;

namespace MapButton
{
    // A folded paper map with a route drawn across it, drawn into a texture so the mod ships no image.
    internal static class Icon
    {
        private const int N = 64;

        public static Texture2D Make()
        {
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var light = new Color32(236, 226, 196, 255);
            var dark = new Color32(198, 186, 148, 255);
            var ink = new Color32(30, 30, 30, 255);
            var route = new Color32(190, 40, 30, 255);
            var clear = new Color32(0, 0, 0, 0);
            var px = new Color32[N * N];
            const float left = 4f, right = 60f, panel = (right - left) / 3f;
            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;
                    Color32 c = clear;
                    if (fx >= left && fx <= right)
                    {
                        int i = Mathf.Min(2, (int)((fx - left) / panel));
                        float t = (fx - left - i * panel) / panel;
                        // Even panels slope down to the right, odd ones up: the folds.
                        float lift = (i % 2 == 0 ? t : 1f - t) * 6f;
                        float bottom = 8f + lift, top = 56f - (6f - lift);
                        if (fy >= bottom && fy <= top)
                        {
                            bool edge = fy - bottom < 2.2f || top - fy < 2.2f || fx - left < 2.2f || right - fx < 2.2f;
                            bool fold = i > 0 && t * panel < 1.2f;
                            c = edge || fold ? ink : i % 2 == 0 ? light : dark;
                            // A railroad: a wavy line across the map.
                            float ry = 30f + 9f * Mathf.Sin((fx - left) / (right - left) * Mathf.PI * 2f);
                            if (!edge && Mathf.Abs(fy - ry) < 2.2f)
                                c = route;
                        }
                    }
                    px[y * N + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return tex;
        }
    }
}
