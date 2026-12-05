using System.Collections.Generic;
using UnityEngine;

namespace AlBorg
{
    // Shows a number as a row of pre-rendered digit sprites.
    public class DigitRow
    {
        static Sprite[] digitSprites;

        readonly Transform root;
        readonly float height;
        readonly int order;
        readonly List<SpriteRenderer> items = new List<SpriteRenderer>();

        public DigitRow(Transform parent, string name, float height, int order)
        {
            this.height = height;
            this.order = order;
            root = new GameObject(name).transform;
            root.SetParent(parent, false);
        }

        public Transform Root { get { return root; } }

        public Color Color
        {
            set
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i] != null) items[i].color = value;
                }
            }
        }

        public void SetPosition(float x, float y)
        {
            root.localPosition = new Vector3(x, y, 0f);
        }

        static Sprite Digit(int d)
        {
            if (digitSprites == null) digitSprites = new Sprite[10];
            if (d < 0 || d > 9) d = 0;
            if (digitSprites[d] == null)
            {
                Texture2D tex = Resources.Load<Texture2D>("Text/d" + d);
                if (tex == null)
                {
                    digitSprites[d] = Art.White;
                }
                else
                {
                    digitSprites[d] = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height),
                        new Vector2(0.5f, 0.5f), 100f);
                }
            }
            return digitSprites[d];
        }

        public void Set(int value)
        {
            if (value < 0) value = 0;
            string s = value.ToString();
            List<int> ds = new List<int>();
            for (int i = 0; i < s.Length; i++) ds.Add(s[i] - '0');

            while (items.Count < ds.Count)
            {
                SpriteRenderer sr = Art.NewSprite("digit", root, Digit(0), order);
                items.Add(sr);
            }

            float gap = height * 0.12f;
            float total = 0f;
            float[] widths = new float[ds.Count];
            for (int i = 0; i < ds.Count; i++)
            {
                Sprite sp = Digit(ds[i]);
                widths[i] = Art.WidthForHeight(sp, height);
                total += widths[i];
                if (i > 0) total += gap;
            }

            float x = -total * 0.5f;
            for (int i = 0; i < items.Count; i++)
            {
                SpriteRenderer sr = items[i];
                bool used = i < ds.Count;
                if (sr.gameObject.activeSelf != used) sr.gameObject.SetActive(used);
                if (!used) continue;
                sr.sprite = Digit(ds[i]);
                Art.FitWidth(sr, widths[i]);
                sr.transform.localPosition = new Vector3(x + widths[i] * 0.5f, 0f, 0f);
                x += widths[i] + gap;
            }
        }

        public void SetActive(bool on)
        {
            root.gameObject.SetActive(on);
        }
    }
}
