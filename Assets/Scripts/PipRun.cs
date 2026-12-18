using System.Collections.Generic;
using UnityEngine;

namespace LanternHollow
{
    internal sealed partial class PipRun
    {
        public Transform root { get; }
        public Transform bag { get; }
        public Transform farThigh { get; }
        public Transform farBoot { get; }
        public Transform nearThigh { get; }
        public Transform nearBoot { get; }
        public Transform torso { get; }
        public Transform arm { get; }

        private readonly List<Texture2D> textures = new List<Texture2D>();
        private readonly List<Sprite> sprites = new List<Sprite>();
        private readonly float unit;
        private float phase;
        private float jumpPhase;

        public PipRun(Sprite source, float height)
        {
            unit = height / 350f;
            root = new GameObject("Pip run").transform;
            root.localScale = Vector3.one * unit;
            root.gameObject.SetActive(false);

            var tex = source.texture;
            int sx = (int)source.rect.x, sy = (int)source.rect.y;
            int sw = (int)source.rect.width, sh = (int)source.rect.height;
            var all = tex.GetPixels32();
            Color32[] src = new Color32[sw * sh];
            for (int row = 0; row < sh; ++row)
                System.Array.Copy(all, (sy + row) * tex.width + sx, src, row * sw, sw);

            bag = Make("bag", src, sw, sh, new Vector2(136, 208),
                new (int y, int l, int r)[] { (170, 129, 146), (209, 127, 150), (215, 126, 179), (269, 124, 179) },
                10, Color.white);
            farThigh = Make("farThigh", src, sw, sh, new Vector2(106, 211),
                new (int y, int l, int r)[] { (190, 83, 126), (234, 82, 125), (265, 86, 125) },
                11, new Color32(205, 215, 230, 255));
            farBoot = Make("farBoot", src, sw, sh, new Vector2(106, 258),
                new (int y, int l, int r)[] { (242, 89, 125), (272, 88, 125), (288, 87, 125), (310, 88, 124), (317, 90, 143), (336, 98, 150), (343, 100, 150) },
                12, new Color32(205, 215, 230, 255));
            nearThigh = Make("nearThigh", src, sw, sh, new Vector2(70, 211),
                new (int y, int l, int r)[] { (190, 56, 97), (224, 64, 98), (238, 57, 94), (242, 40, 93), (268, 38, 89) },
                13, Color.white);
            nearBoot = Make("nearBoot", src, sw, sh, new Vector2(70, 260),
                new (int y, int l, int r)[] { (245, 40, 90), (267, 36, 89), (289, 36, 84), (294, 36, 81), (320, 36, 81), (328, 36, 97), (350, 36, 101) },
                14, Color.white);
            torso = Make("torso", src, sw, sh, new Vector2(88, 207),
                new (int y, int l, int r)[] { (0, 0, 150), (150, 0, 150), (180, 0, 130), (190, 0, 128), (193, 60, 126), (207, 63, 126), (216, 65, 126) },
                15, Color.white);
            arm = Make("arm", src, sw, sh, new Vector2(45, 112),
                new (int y, int l, int r)[] { (89, 38, 49), (100, 30, 60), (112, 26, 66), (136, 20, 62), (157, 15, 56), (190, 20, 57), (218, 28, 65), (239, 29, 67) },
                16, Color.white);
        }

        private Transform Make(string name, Color32[] src, int sw, int sh, Vector2 pivot,
            (int y, int l, int r)[] keys, int order, Color tint)
        {
            int minY = keys[0].y, maxY = keys[0].y, minL = keys[0].l, maxR = keys[0].r;
            for (int i = 1; i < keys.Length; i++)
            {
                minY = Mathf.Min(minY, keys[i].y);
                maxY = Mathf.Max(maxY, keys[i].y);
                minL = Mathf.Min(minL, keys[i].l);
                maxR = Mathf.Max(maxR, keys[i].r);
            }

            int width = maxR - minL + 1;
            int h = maxY - minY + 1;
            Color32[] pixels = new Color32[width * h];

            for (int i = 0; i < keys.Length - 1; i++)
            {
                var k0 = keys[i];
                var k1 = keys[i + 1];
                int rows = k1.y - k0.y;
                for (int dy = 0; dy <= rows; dy++)
                {
                    float t = rows > 0 ? (float)dy / rows : 0f;
                    int left = Mathf.RoundToInt(Mathf.Lerp(k0.l, k1.l, t));
                    int right = Mathf.RoundToInt(Mathf.Lerp(k0.r, k1.r, t));
                    int ty = maxY - (k0.y + dy);
                    for (int x = left; x <= right; x++)
                    {
                        int px = Mathf.Clamp(Mathf.RoundToInt(x * sw / 179f), 0, sw - 1);
                        int py = Mathf.Clamp(Mathf.RoundToInt((350f - (k0.y + dy)) * sh / 350f), 0, sh - 1);
                        pixels[ty * width + (x - minL)] = src[py * sw + px];
                    }
                }
            }

            var t2d = new Texture2D(width, h, TextureFormat.RGBA32, false);
            t2d.wrapMode = TextureWrapMode.Clamp;
            t2d.SetPixels32(pixels);
            t2d.Apply(false, true);
            textures.Add(t2d);

            float pvtX = pivot.x - minL;
            float pvtY = maxY - pivot.y;
            var sprite = Sprite.Create(t2d, new Rect(0, 0, width, h), new Vector2(pvtX / width, pvtY / h), 1f, 0, SpriteMeshType.FullRect);
            sprites.Add(sprite);

            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = order;

            return go.transform;
        }

        public void Pose(Vector3 center, bool facingRight, bool running, bool jumping, float distance)
        {
            if (!running && !jumping)
            {
                if (root.gameObject.activeSelf) root.gameObject.SetActive(false);
                phase = 0f;
                jumpPhase = 0f;
                return;
            }
            if (!root.gameObject.activeSelf) root.gameObject.SetActive(true);

            root.position = center;
            float s = facingRight ? unit : -unit;
            root.localScale = new Vector3(s, unit, unit);

            if (jumping)
            {
                jumpPhase += Time.deltaTime / Tuning.JumpAnimTime;
                jumpPhase = Mathf.Clamp01(jumpPhase);

                float p = jumpPhase * Mathf.PI;
                float sinP = Mathf.Sin(p);
                float tuck = 45f * sinP;
                float bob = 8f * sinP;
                Vector3 H = new Vector3(0f, -36f + bob, 0f);

                // Far leg tucking up
                float fTa = 8f + 20f * sinP;
                Vector3 fTp = H + new Vector3(12f, 6f, 0f);
                farThigh.localPosition = fTp;
                farThigh.localRotation = Quaternion.Euler(0f, 0f, fTa);

                Vector3 fBd = Quaternion.Euler(0f, 0f, fTa) * new Vector3(0f, -47f, 0f);
                Vector3 fBp = fTp + fBd;
                float fBa = -8f - 50f * sinP;
                farBoot.localPosition = fBp;
                farBoot.localRotation = Quaternion.Euler(0f, 0f, fBa);

                // Near leg tucking up
                float nTa = 15f + tuck;
                Vector3 nTp = H + new Vector3(-12f, 6f, 0f);
                nearThigh.localPosition = nTp;
                nearThigh.localRotation = Quaternion.Euler(0f, 0f, nTa);

                Vector3 nBd = Quaternion.Euler(0f, 0f, nTa) * new Vector3(0f, -49f, 0f);
                Vector3 nBp = nTp + nBd;
                float nBa = -10f - 25f * sinP;
                nearBoot.localPosition = nBp;
                nearBoot.localRotation = Quaternion.Euler(0f, 0f, nBa);

                // Torso leaning back
                float torsoLean = -10f + 10f * sinP;
                Vector3 tp = H + new Vector3(0f, 4f, 0f);
                torso.localPosition = tp;
                torso.localRotation = Quaternion.Euler(0f, 0f, torsoLean);

                // Arm reaching forward
                Vector3 ao = Quaternion.Euler(0f, 0f, torsoLean) * new Vector3(-43f, 95f, 0f);
                Vector3 ap = tp + ao;
                float aa = 15f + 20f * sinP;
                arm.localPosition = ap;
                arm.localRotation = Quaternion.Euler(0f, 0f, aa);

                // Bag bouncing slightly
                float bagY = 2f + 3f * sinP;
                Vector3 bp = H + new Vector3(46f + 6f * Mathf.Cos(jumpPhase * 2f * Mathf.PI), bagY, 0f);
                float ba = 5f * sinP;
                bag.localPosition = bp;
                bag.localRotation = Quaternion.Euler(0f, 0f, ba);
            }
            else
            {
                jumpPhase = 0f;
                phase += Mathf.Abs(distance) * 2f * Mathf.PI / Tuning.RunStride;
                phase = Mathf.Repeat(phase, 2f * Mathf.PI);

                float p = phase;
                float cosP = Mathf.Cos(p);
                float sinP = Mathf.Sin(p);
                // Smooth ease-in-out hip bob instead of raw sin
                float hipY = -36f - 2f * sinP;
                Vector3 H = new Vector3(0f, hipY, 0f);

                // Far leg (t = phase + pi)
                float ft = phase + Mathf.PI;
                float fTa = 10f + 32f * Mathf.Cos(ft + 0.73f);
                Vector3 fTp = H + new Vector3(12f, 0f, 0f);
                farThigh.localPosition = fTp;
                farThigh.localRotation = Quaternion.Euler(0f, 0f, fTa);

                Vector3 fBd = Quaternion.Euler(0f, 0f, fTa) * new Vector3(0f, -47f, 0f);
                Vector3 fBp = fTp + fBd;
                float fBa = -29f + 35f * Mathf.Cos(ft + 0.1f);
                farBoot.localPosition = fBp;
                farBoot.localRotation = Quaternion.Euler(0f, 0f, fBa);

                // Near leg (t = phase) - slight phase overlap with far leg
                float nt = phase;
                float nTa = 10f + 32f * Mathf.Cos(nt + 0.73f);
                Vector3 nTp = H + new Vector3(-12f, 0f, 0f);
                nearThigh.localPosition = nTp;
                nearThigh.localRotation = Quaternion.Euler(0f, 0f, nTa);

                Vector3 nBd = Quaternion.Euler(0f, 0f, nTa) * new Vector3(0f, -49f, 0f);
                Vector3 nBp = nTp + nBd;
                float nBa = -29f + 35f * Mathf.Cos(nt + 0.1f);
                nearBoot.localPosition = nBp;
                nearBoot.localRotation = Quaternion.Euler(0f, 0f, nBa);

                // Torso subtle counter-rotation against leg drive
                float torsoLean = -4f + 2f * cosP;
                Vector3 tp = H + new Vector3(0f, 4f, 0f);
                torso.localPosition = tp;
                torso.localRotation = Quaternion.Euler(0f, 0f, torsoLean);

                // Arm pump opposed to legs, coordinated with torso
                Vector3 ao = Quaternion.Euler(0f, 0f, torsoLean) * new Vector3(-43f, 95f, 0f);
                Vector3 ap = tp + ao;
                float aa = 2f - 28f * Mathf.Cos(phase + 0.6f);
                arm.localPosition = ap;
                arm.localRotation = Quaternion.Euler(0f, 0f, aa);

                // Bag gentle counter-bob
                float bagY = 2f + 1.5f * sinP;
                Vector3 bp = H + new Vector3(46f + 3f * Mathf.Cos(phase + 0.6f), bagY, 0f);
                float ba = 4f * cosP;
                bag.localPosition = bp;
                bag.localRotation = Quaternion.Euler(0f, 0f, ba);
            }
        }

        public void Dispose()
        {
            foreach (var t in textures) if (t) Object.Destroy(t);
            foreach (var s in sprites) if (s) Object.Destroy(s);
            textures.Clear();
            sprites.Clear();
            if (root) Object.Destroy(root.gameObject);
        }
    }
}