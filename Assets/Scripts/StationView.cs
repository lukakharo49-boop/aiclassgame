using System.Collections.Generic;
using UnityEngine;

namespace LanternHollow
{
    // One instance per course. Keep generated graphics out of the physics hierarchy.
    [DefaultExecutionOrder(100)]
    public sealed class StationView : MonoBehaviour
    {
        private PlayerController pip;
        private Camera view;
        private Transform sky, suit;
        private Sprite tile;
        private AudioSource speaker;
        private AudioClip hop, chime, dock, drop;
        private Rigidbody2D body;
        private PipRun run;
        private bool grounded, won;
        private float lastX, noticeUntil, lastCheckpoint;
        private string notice;
        private GUIStyle label;
        private readonly List<Object> owned = new List<Object>();
        private readonly List<Transform> beacons = new List<Transform>();
        private static readonly Color Ink = new Color32(9, 17, 36, 231);
        private static readonly Color Ice = new Color32(106, 241, 238, 255);
        private static readonly Color Gold = new Color32(255, 190, 81, 255);

        private T Keep<T>(T obj) where T : Object { owned.Add(obj); return obj; }
        private void OnDestroy() { foreach (Object o in owned) if (o) Destroy(o); run?.Dispose(); }

        // Imported JPEGs have a white studio background. Read once through the GPU
        // so the original assets stay unchanged and need no read/write import flag.
        private Sprite Cutout(string key)
        {
            var source = Resources.Load<Texture2D>(key);
            int w = source.width, h = source.height;
            var target = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            var prior = RenderTexture.active;
            var tex = Keep(new Texture2D(w, h, TextureFormat.RGBA32, true));
            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
            }
            finally
            {
                RenderTexture.active = prior;
                RenderTexture.ReleaseTemporary(target);
            }
            Color32[] pixels = tex.GetPixels32();
            int left = w, right = 0, low = h, high = 0;
            for (int i = 0; i < pixels.Length; ++i)
            {
                var c = pixels[i];
                int x = i % w, y = i / w;
                int value = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
                c.a = (byte)Mathf.Clamp((248 - value) * 9, 0, 255);
                if (x < w / 5 || x > 4 * w / 5) c.a = 0;
                pixels[i] = c;
                if (c.a < 200) continue;
                left = Mathf.Min(x, left); right = Mathf.Max(x, right);
                low = Mathf.Min(y, low); high = Mathf.Max(y, high);
            }
            tex.SetPixels32(pixels);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(true, key != "Pip");
            return Sheet(tex, new Rect(left, low, right-left+1, high-low+1));
        }

        private Sprite Sheet(Texture2D tex, Rect rect) =>
            Keep(Sprite.Create(tex, rect, Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect));

        private Transform Draw(string id, Sprite sprite, Vector2 pos, Vector2 size, Color tint, int layer)
        {
            var tr = new GameObject(id).transform;
            tr.position = pos;
            tr.localScale = new Vector3(size.x / sprite.bounds.size.x, size.y / sprite.bounds.size.y, 1);
            var sr = tr.gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = layer;
            return tr;
        }

        private Transform Strip(string id, float x, float y, float w, float h, Color tone, int layer = 1)
            => Draw(id, tile, new Vector2(x, y), new Vector2(w, h), tone, layer);

        private void Deck(Bounds b)
        {
            float x = b.center.x, y = b.max.y, w = b.size.x;
            Strip("Hull", x, y-.75f, w, 1.5f, new Color32(15,26,47,255));
            Strip("Gunmetal", x, y-.082f, w, .164f, new Color32(48,77,97,255), 2);
            Strip("Lip", x, y-.018f, w, .036f, new Color32(167,217,225,255), 3);
            Strip("Seam", x, y-.20f, w, .024f, new Color32(77,102,126,255), 2);
            for (float a = b.min.x + .26f; a < b.max.x - .2f; a += .56f)
            {
                Strip("Plating", a, y-.78f, .52f, 1.04f, new Color32(24,43,65,255), 2);
                Strip("Vent", a, y-.36f, .31f, .05f, Ink, 3);
                Strip("Fastener", a, y-.10f, .054f, .032f, Ink, 3);
            }
            foreach (float dir in new[]{-1f, 1f})
            {
                float edge = x + dir * (w*.5f-.19f);
                Strip("Warning", edge, y-.085f, .38f, .17f, Gold, 4);
                for (int j=-1; j<=1; ++j)
                    Strip("Stripe", edge+j*.12f, y-.085f,.06f,.17f,Ink,5).rotation = Quaternion.Euler(0,0,-24);
                Strip("Edge lamp",edge,y-.24f,.27f,.04f,Gold,4);
            }
        }

        private void Start()
        {
            pip = GetComponent<PlayerController>();
            body = GetComponent<Rigidbody2D>();
            view = Camera.main;
            var bg = Resources.Load<Texture2D>("Orbit");
            tile = Sheet(Texture2D.whiteTexture, new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height));
            sky = Draw("Orbital shipyard", Sheet(bg,new Rect(0,0,bg.width,bg.height)), view.transform.position,
                Vector2.one, Color.white, -30);
            var hero = Cutout("Pip");
            float height = Tuning.PlayerColliderHeight;
            suit = Draw("Pip suit",hero,transform.position,new Vector2(height*hero.rect.width/hero.rect.height,height),Color.white,10);
            run = new PipRun(hero, height);
            hero.texture.Apply(false, true);
            var panel = Cutout("Panel");
            var door = Cutout("Door");
            Physics2D.SyncTransforms();
            foreach (var box in FindObjectsByType<BoxCollider2D>())
            {
                var b = box.bounds;
                if (box.GetComponent<Obstacle>())
                    Draw("Wreckage",panel,b.center,b.size,Color.white,6);
                else if (box.GetComponent<Exit>())
                {
                    Draw("Airlock",door,b.center,b.size,Color.white,5);
                    Strip("Exit light",b.center.x,b.max.y+.07f,b.size.x,.042f,Ice,6);
                }
                else if (!box.isTrigger && b.size.x > b.size.y && box.gameObject != gameObject)
                    Deck(b);
            }
            foreach (var cp in FindObjectsByType<Checkpoint>())
            {
                float x = cp.transform.position.x;
                float y = Tuning.FloorY + Tuning.FloorThickness*.5f;
                Strip("Relay",x,y+.32f,.026f,.64f,Ink,4);
                var light = Strip("Signal",x,y+.65f,.13f,.13f,Gold,5);
                light.rotation = Quaternion.Euler(0,0,45);
                beacons.Add(light);
            }
            speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            hop = Tone(290,610,.14f); drop = Tone(300,85,.28f);
            chime = Tone(660,990,.26f); dock = Tone(440,1320,.74f);
            Sprite Prop(string key)
            {
                var tex = Resources.Load<Texture2D>(key);
                return Sheet(tex,new Rect(0,0,tex.width,tex.height));
            }
            var cell = Prop("Cell");
            var drone = Prop("Drone");
            var dish = Prop("Dish");
            var tug = Prop("Tug");
            for (int s=0; s<Tuning.SectorCount; s++)
            {
                float offset = s*Tuning.SectorLength;
                Draw("Power cell",cell,new Vector2(offset+Tuning.PanelX(s,0),1.2f),Vector2.one*.42f,Color.white,7);
                Draw("Scout",drone,new Vector2(offset+9.75f,1.94f),Vector2.one*.68f,Color.white,-2);
                Draw("Dish",dish,new Vector2(offset+12f,.29f),new Vector2(.95f,1f),new Color32(143,181,209,210),-4);
                Draw("Tug",tug,new Vector2(offset+21f,2.1f),new Vector2(1.42f,1.2f),new Color32(178,208,239,220),-6);
            }
            lastX = transform.position.x;
            LateUpdate();
        }

        private AudioClip Tone(float from,float to,float duration)
        {
            const int rate = 22050;
            var samples = new float[(int)(rate*duration)];
            float phase = 0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)samples.Length;
                phase += 2*Mathf.PI*Mathf.Lerp(from,to,t)/rate;
                samples[i] = Mathf.Sin(phase)*Mathf.Sin(Mathf.PI*t)*(1-t)*.24f;
            }
            var clip=Keep(AudioClip.Create("Station tone",samples.Length,1,rate,false));
            clip.SetData(samples,0);
            return clip;
        }

        private void LateUpdate()
        {
            if (!sky) return;
            Vector3 p = transform.position;
            float span = view.orthographicSize * 2;
            float width = Mathf.Max(span*2,span*view.aspect*1.1f);
            sky.localScale = new Vector3(width/sky.GetComponent<SpriteRenderer>().sprite.bounds.size.x,
                width*.5f/sky.GetComponent<SpriteRenderer>().sprite.bounds.size.y,1);
            var eye = view.transform.position;
            sky.position = new Vector3(eye.x+(width-span*view.aspect)*(.5f-pip.Progress)*.82f,eye.y,0);
            bool running = pip.IsOnGround && !pip.HasWon && Mathf.Abs(body.linearVelocity.x) > Tuning.RunThreshold;
            bool jumping = !pip.IsOnGround && !pip.HasWon;
            run.Pose(p, pip.FacingRight, running, jumping, Mathf.Abs(body.linearVelocity.x) * Time.deltaTime);
            suit.gameObject.SetActive(!running && !jumping);
            if (!running && !jumping)
            {
                float t = Time.time * 8f + p.x * 3f;
                float sway = Mathf.Sin(t) * 0.018f;
                suit.position = p + Vector3.up * sway;
                suit.rotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 0.7f) * 2f - body.linearVelocity.x * 0.8f);
                suit.GetComponent<SpriteRenderer>().flipX = !pip.FacingRight;
            }
            if (grounded && !pip.IsOnGround && body.linearVelocity.y > 0) speaker.PlayOneShot(hop);
            grounded = pip.IsOnGround;
            if (pip.HasWon && !won) speaker.PlayOneShot(dock);
            won = pip.HasWon;
            if (Mathf.Abs(lastX-p.x)>1)
            {
                notice = "REDEPLOYED";
                noticeUntil = Time.time+1;
                speaker.PlayOneShot(drop);
            }
            foreach (var beacon in beacons)
            {
                bool passed = pip.CheckpointX >= beacon.position.x;
                var sr = beacon.GetComponent<SpriteRenderer>();
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 5f + beacon.position.x);
                sr.color = passed ? Ice : Color.Lerp(Gold, new Color32(180, 140, 60, 255), pulse);
                if (passed && lastCheckpoint < beacon.position.x)
                {
                    speaker.PlayOneShot(chime);
                    notice = "CHECKPOINT";
                    noticeUntil = Time.time + 1f;
                }
            }
            lastCheckpoint = pip.CheckpointX;
            lastX = p.x;
        }

        private void RectFill(float x,float y,float w,float h,Color c)
        {
            GUI.color=c;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }

        private void Caption(float x,float y,float w,string copy,int size,Color tone,TextAnchor anchor)
        {
            label.fontSize=size;
            label.alignment=anchor;
            label.normal.textColor=tone;
            GUI.Label(new Rect(x,y,w,size*1.6f),copy,label);
        }

        private void OnGUI()
        {
            if (!pip || Event.current.type!=EventType.Repaint) return;
            if(label==null) label=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=false};
            var old=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            float w=Screen.width/scale,h=Screen.height/scale;
            RectFill(32,32,315,78,Ink);
            RectFill(32,32,5,78,Ice);
            int sector = Mathf.Clamp(1 + Mathf.FloorToInt(pip.Position.x / Tuning.SectorLength),1,Tuning.SectorCount);
            Caption(54,41,270,"SECTOR   " + sector.ToString("00") + "   /   " + Tuning.SectorCount,24,Color.white,TextAnchor.MiddleLeft);
            RectFill(56,86,265,5,new Color32(58,78,97,255));
            var fillW = 265f * Mathf.SmoothStep(0,1,won?1f:pip.Progress);
            RectFill(56,86,fillW,5,Ice);
            if(!won) RectFill(w-304,32,272,52,Ink);
            if(!won) Caption(w-294,41,252,"REACH THE AIRLOCK  >",20,Gold,TextAnchor.MiddleCenter);
            if(won)
            {
                RectFill(w/2-270,h*.33f,540,146,Ink);
                RectFill(w/2-270,h*.33f,540,5,Ice);
                Caption(w/2-270,h*.33f+16,540,"AIRLOCK REACHED",42,Ice,TextAnchor.MiddleCenter);
                Caption(w/2-270,h*.33f+85,540,"R    /    RUN AGAIN",24,Color.white,TextAnchor.MiddleCenter);
            }
            else
            {
                RectFill(w/2-285,h-72,570,46,Ink);
                Caption(w/2-285,h-65,570,"A/D   MOVE        SPACE   JUMP        R   RESET",20,Color.white,TextAnchor.MiddleCenter);
                if(Time.time<noticeUntil)
                {
                    float noticeAlpha = 1f - Mathf.Clamp01((Time.time - (noticeUntil-0.5f)) * 2f);
                    label.normal.textColor = new Color(Ice.r, Ice.g, Ice.b, noticeAlpha);
                    Caption(w/2-170,85,340,notice,26,new Color(Ice.r, Ice.g, Ice.b, noticeAlpha),TextAnchor.MiddleCenter);
                    label.normal.textColor = Ice;
                }
            }
            GUI.matrix=old;
        }
    }
}


