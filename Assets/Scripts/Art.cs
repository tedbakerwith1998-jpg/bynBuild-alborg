using UnityEngine;

namespace AlBorg
{
    // Builds every sprite the game needs at runtime, so the project ships no
    // imported art that could break on a fresh checkout.
    public static class Art
    {
        static Sprite rounded;
        static Sprite white;

        public static Sprite White
        {
            get
            {
                if (white == null)
                {
                    Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                    tex.filterMode = FilterMode.Bilinear;
                    Color32[] px = new Color32[16];
                    for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
                    tex.SetPixels32(px);
                    tex.Apply();
                    white = Sprite.Create(tex, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
                    white.name = "white";
                }
                return white;
            }
        }

        // Rounded rectangle with a 9-slice border, so a block keeps round corners
        // at any width.
        public static Sprite Rounded
        {
            get
            {
                if (rounded == null)
                {
                    const int size = 128;
                    const int radius = 26;
                    Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    tex.filterMode = FilterMode.Bilinear;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    Color32[] px = new Color32[size * size];
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float a = CornerAlpha(x, y, size, radius);
                            px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                        }
                    }
                    tex.SetPixels32(px);
                    tex.Apply();
                    float b = radius + 1f;
                    rounded = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f),
                        100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
                    rounded.name = "rounded";
                }
                return rounded;
            }
        }

        static float CornerAlpha(int x, int y, int size, int radius)
        {
            float cx = Mathf.Clamp(x + 0.5f, radius, size - radius);
            float cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
            float dx = x + 0.5f - cx;
            float dy = y + 0.5f - cy;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(radius - d + 0.5f);
        }

        public static Sprite Gradient(Color bottom, Color top)
        {
            const int h = 128;
            Texture2D tex = new Texture2D(2, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] px = new Color32[2 * h];
            for (int y = 0; y < h; y++)
            {
                Color c = Color.Lerp(bottom, top, y / (float)(h - 1));
                Color32 c32 = c;
                px[y * 2] = c32;
                px[y * 2 + 1] = c32;
            }
            tex.SetPixels32(px);
            tex.Apply();
            Sprite s = Sprite.Create(tex, new Rect(0f, 0f, 2f, h), new Vector2(0.5f, 0.5f), 100f);
            s.name = "gradient";
            return s;
        }

        // Arabic labels are pre-rendered PNGs in Resources/Text, so the game never
        // depends on font shaping at runtime.
        public static Sprite Label(string name)
        {
            Texture2D tex = Resources.Load<Texture2D>("Text/" + name);
            if (tex == null)
            {
                Debug.LogWarning("[AlBorg] missing label texture: Text/" + name);
                return White;
            }
            Sprite s = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            s.name = "label_" + name;
            return s;
        }

        public static SpriteRenderer NewSprite(string name, Transform parent, Sprite sprite, int order)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        public static void FitWidth(SpriteRenderer sr, float worldWidth)
        {
            if (sr == null || sr.sprite == null) return;
            float w = sr.sprite.rect.width / sr.sprite.pixelsPerUnit;
            if (w <= 0f) return;
            float k = worldWidth / w;
            sr.transform.localScale = new Vector3(k, k, 1f);
        }

        public static void FitSize(SpriteRenderer sr, float worldWidth, float worldHeight)
        {
            if (sr == null || sr.sprite == null) return;
            float w = sr.sprite.rect.width / sr.sprite.pixelsPerUnit;
            float h = sr.sprite.rect.height / sr.sprite.pixelsPerUnit;
            if (w <= 0f || h <= 0f) return;
            sr.transform.localScale = new Vector3(worldWidth / w, worldHeight / h, 1f);
        }

        public static float WidthForHeight(Sprite sprite, float worldHeight)
        {
            if (sprite == null) return 0f;
            return worldHeight * (sprite.rect.width / sprite.rect.height);
        }
    }
}
