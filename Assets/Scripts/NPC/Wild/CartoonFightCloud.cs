using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 90s cartoon "fight cloud", pixel-art version. Several clouds boil in place side by side
/// (close together they merge into one big brawl), while stars fly out of them.
/// Optional extras: lightning, symbols, junk and comic words ("POW!").
///
/// Each frame it draws itself into one point-filtered texture, so every pixel sits on
/// the same grid with a crisp 1-pixel ink outline and a fixed palette.
///
/// Setup: add this to an empty GameObject and press Play. Works in Built-in, URP and HDRP.
/// </summary>
public class CartoonFightCloud : MonoBehaviour
{
    [Header("Pixel canvas")]
    [Tooltip("Size the canvas automatically to fit all the clouds plus room for flying objects.")]
    public bool autoCanvasSize = true;
    [Tooltip("Only used when Auto Canvas Size is off.")]
    public int canvasWidth = 192;
    public int canvasHeight = 160;
    [Tooltip("Extra room (in pixels) around the clouds for stars and dust when sizing automatically.")]
    public int canvasMargin = 36;
    [Tooltip("Match this to the Pixels Per Unit of the rest of your pixel art.")]
    public int pixelsPerUnit = 16;

   
    public enum GroupShape { Blob, Pile }

    [Tooltip("How many fight clouds in the group.")]
    [Range(1, 30)] public int cloudCount = 9;
    [Tooltip("Blob = rounded, uneven mass. Pile = wide at the bottom, narrow at the top.")]
    public GroupShape groupShape = GroupShape.Blob;
    [Tooltip("Width of the area the cloud centres are scattered in, in pixels.")]
    public float groupWidth = 50f;
    [Tooltip("Height of the area the cloud centres are scattered in, in pixels.")]
    public float groupHeight = 70f;
    [Tooltip("How bumpy and uneven the outline of the group is.")]
    [Range(0f, 0.6f)] public float irregularity = 0.3f;
    [Tooltip("Random nudge of each cloud's position.")]
    [Range(0f, 0.4f)] public float layoutJitter = 0.15f;
    [Tooltip("How much cloud sizes vary. Edge clouds are also a bit smaller than middle ones.")]
    [Range(0f, 0.6f)] public float sizeVariation = 0.3f;
    public int puffsPerCloud = 18;
    [Tooltip("Size of each cloud, in pixels.")]
    public float cloudRadius = 16f;
    public Vector2 puffRadiusRange = new Vector2(7f, 11.5f);

    [Header("Cloud palette")]
    public Color32 inkColor = new Color32(26, 18, 20, 255);
    public Color32 shadowColor = new Color32(184, 164, 140, 255);
    public Color32 lightColor = new Color32(242, 234, 214, 255);

    [Header("Object palette")]
    public Color32 yellowColor = new Color32(255, 210, 63, 255);
    public Color32 redColor = new Color32(214, 62, 52, 255);
    public Color32 whiteColor = new Color32(252, 250, 244, 255);
    public Color32 grayColor = new Color32(150, 156, 170, 255);
    public Color32 darkGrayColor = new Color32(84, 88, 102, 255);
    public Color32 brownColor = new Color32(150, 96, 52, 255);

    [Header("Shading")]
    [Range(0.4f, 0.95f)] public float highlightSize = 0.75f;
    [Tooltip("Where the light comes from, in pixels.")]
    public Vector2 highlightOffset = new Vector2(-2.5f, 2.5f);
    [Tooltip("Checkerboard dither on the border between light and shadow.")]
    public bool dither = true;

    [Header("Animation")]
    [Tooltip("12 = animated 'on twos', the classic cartoon frame rate.")]
    public float framesPerSecond = 12f;
    [Tooltip("How much each puff jitters per frame (the 'boil').")]
    public float boilAmount = 0.12f;
    [Tooltip("Degrees per second the puffs churn. Each cloud picks its own direction.")]
    public float churnSpeed = 220f;
    [Tooltip("Random squash and stretch per frame. The clouds' positions never move.")]
    public float squashAmount = 0.08f;

    [Header("Flying objects")]
    public bool stars = true;
    public bool lightning = false;
    [Tooltip("# and ! symbols and dizzy spirals.")]
    public bool symbols = false;
    [Tooltip("Bones, teeth and frying pans.")]
    public bool junk = false;
    public Vector2 popOutInterval = new Vector2(0.08f, 0.25f);
    public int maxObjects = 14;
    public float objectLifetime = 0.7f;
    [Tooltip("Pixels per second.")]
    public Vector2 objectSpeedRange = new Vector2(45f, 75f);
    [Tooltip("Pixels per second squared. Makes objects arc back down.")]
    public float gravity = 120f;
    [Tooltip("Rotate objects 90 degrees every frame, like hand-drawn tumbling.")]
    public bool tumble = true;

    [Header("Comic words")]
    public bool words = false;
    [Tooltip("Letters available: A B C H K M O P R S T U W Z ! and space.")]
    public string[] wordList = { "POW!", "BAM!", "ZAP", "WHAM", "CRASH" };
    public Vector2 wordInterval = new Vector2(0.8f, 1.8f);
    public float wordLifetime = 0.45f;

    [Header("Dust")]
    public bool spawnDust = true;
    public Vector2 dustInterval = new Vector2(0.04f, 0.12f);
    public float dustLifetime = 0.5f;
    public Vector2 dustRadiusRange = new Vector2(2.5f, 4.5f);
    [Tooltip("Pixels per second.")]
    public Vector2 dustSpeedRange = new Vector2(35f, 60f);

    [Header("Sorting")]
    public string sortingLayer = "Default";
    public int sortingOrder = 0;

    [Header("Lifetime")]
    public bool loop = true;
    [Tooltip("Seconds before it poofs away (only used when Loop is off).")]
    public float duration = 4f;
    [Tooltip("Turn on in a 3D game so the clouds always face the camera.")]
    public bool faceCamera = false;

    // ---------------- internals ----------------
    class Puff { public Vector2 basePos, pos; public float baseRadius, radius; }
    class Cloud
    {
        public Vector2 center;
        public float scale = 1f;
        public float churnDir;
        public float bound; // radius that contains every puff this frame, for fast skipping
        public readonly List<Puff> puffs = new List<Puff>();
    }
    class Dust { public Vector2 pos, vel; public float age, radius; }
    class PopOut
    {
        public string[] bitmap;
        public Vector2 pos, vel;
        public float age, life;
        public int rot, spinDir;
        public bool isWord;
    }

    const byte EMPTY = 0, INK = 1, SHADOW = 2, LIGHT = 3,
               YELLOW = 4, RED = 5, WHITE = 6, GRAY = 7, DARK = 8, BROWN = 9;
    const float IntroTime = 0.25f, OutroTime = 0.3f;

    // Bitmaps: '.' empty, y yellow, r red, w white, g gray, d dark gray, b brown, k ink.
    // An ink outline is added around every shape automatically.
    static readonly string[] BigStar =
    {
        "....y....",
        "...yyy...",
        "...ywy...",
        "yyyywyyyy",
        ".yyyyyyy.",
        "..yyyyy..",
        "..yyyyy..",
        ".yyy.yyy.",
        ".yy...yy.",
    };
    static readonly string[] Sparkle =
    {
        "..w..",
        "..w..",
        "wwyww",
        "..w..",
        "..w..",
    };
    static readonly string[] Bolt =
    {
        "..yyyy",
        ".yyyy.",
        ".yyy..",
        "yyyyyy",
        "..yyy.",
        "..yy..",
        ".yy...",
        ".y....",
    };
    static readonly string[] Hash =
    {
        ".r.r.",
        "rrrrr",
        ".r.r.",
        "rrrrr",
        ".r.r.",
    };
    static readonly string[] Bang =
    {
        "rr",
        "rr",
        "rr",
        "rr",
        "rr",
        "..",
        "rr",
    };
    static readonly string[] Spiral =
    {
        ".wwwww.",
        "w.....w",
        "w.www.w",
        "w.w.w.w",
        "w.w...w",
        "w.wwwww",
        "w......",
    };
    static readonly string[] Bone =
    {
        "ww.......ww",
        "www.....www",
        ".wwwwwwwww.",
        "www.....www",
        "ww.......ww",
    };
    static readonly string[] Tooth =
    {
        ".www.",
        "wwwww",
        "wwwww",
        "wwwww",
        "ww.ww",
        "w...w",
    };
    static readonly string[] Pan =
    {
        "..ggggg.......",
        ".ggdddgg......",
        "ggdddddgg.....",
        "ggdddddggbbbbb",
        "ggdddddgg.....",
        ".ggdddgg......",
        "..ggggg.......",
    };

    // Tiny 3x5 pixel font for comic words
    static readonly Dictionary<char, string[]> Font = new Dictionary<char, string[]>
    {
        { 'A', new[] { ".#.", "#.#", "###", "#.#", "#.#" } },
        { 'B', new[] { "##.", "#.#", "##.", "#.#", "##." } },
        { 'C', new[] { ".##", "#..", "#..", "#..", ".##" } },
        { 'H', new[] { "#.#", "#.#", "###", "#.#", "#.#" } },
        { 'K', new[] { "#.#", "#.#", "##.", "#.#", "#.#" } },
        { 'M', new[] { "#.#", "###", "###", "#.#", "#.#" } },
        { 'O', new[] { ".#.", "#.#", "#.#", "#.#", ".#." } },
        { 'P', new[] { "##.", "#.#", "##.", "#..", "#.." } },
        { 'R', new[] { "##.", "#.#", "##.", "#.#", "#.#" } },
        { 'S', new[] { ".##", "#..", ".#.", "..#", "##." } },
        { 'T', new[] { "###", ".#.", ".#.", ".#.", ".#." } },
        { 'U', new[] { "#.#", "#.#", "#.#", "#.#", ".#." } },
        { 'W', new[] { "#.#", "#.#", "#.#", "###", "#.#" } },
        { 'Z', new[] { "###", "..#", ".#.", "#..", "###" } },
        { '!', new[] { ".#.", ".#.", ".#.", "...", ".#." } },
        { ' ', new[] { "...", "...", "...", "...", "..." } },
    };

    SpriteRenderer sr;
    Texture2D tex;
    Sprite sprite;
    byte[] label;
    Color32[] pixels;
    readonly Color32[] palette = new Color32[10];

    readonly List<Cloud> clouds = new List<Cloud>();
    readonly List<Dust> dusts = new List<Dust>();
    readonly List<PopOut> popOuts = new List<PopOut>();
    readonly List<string[]> pool = new List<string[]>();

    float clock, frameTimer, nextPopOut, nextWord, nextDust, dieStart, life;
    int frameIndex;
    bool dying;
    int W, H; // actual canvas size in use

    void Start()
    {
        // 1. Scatter the clouds inside an uneven, rounded shape (no grid, no square edges)
        var centers = new List<Vector2>();
        var scales = new List<float>();
        float ph1 = Random.value * 6.28f, ph2 = Random.value * 6.28f, ph3 = Random.value * 6.28f;
        float spin = Random.value * 6.28f;
        for (int i = 0; i < cloudCount; i++)
        {
            // Sunflower spiral spreads points evenly over a disc
            float k = cloudCount == 1 ? 0f : (i + 0.5f) / cloudCount;
            float r = Mathf.Sqrt(k);
            float a = i * 2.39996f + spin;

            // Bumpy outline: the disc's edge is pushed in and out by a few sine waves
            float bump = 1f + irregularity * (0.5f * Mathf.Sin(2f * a + ph1)
                                            + 0.35f * Mathf.Sin(3f * a + ph2)
                                            + 0.15f * Mathf.Sin(5f * a + ph3));
            Vector2 p = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r * bump;
            if (cloudCount > 1) p += Random.insideUnitCircle * layoutJitter;

            if (groupShape == GroupShape.Pile)
            {
                // Wide base, narrow top, like a heap of brawling bodies
                float t = Mathf.Clamp01((p.y + 1f) * 0.5f);
                p.x *= Mathf.Lerp(1.2f, 0.5f, t);
            }

            centers.Add(new Vector2(p.x * groupWidth * 0.5f, p.y * groupHeight * 0.5f));

            // Bigger clouds in the middle, smaller ones around the edge, plus random variety
            float s = Mathf.Lerp(1.1f, 0.8f, r) * (1f + Random.Range(-0.5f, 0.5f) * sizeVariation);
            scales.Add(Mathf.Max(0.4f, s));
        }

        // Re-centre the whole group on the GameObject
        float puffReach = cloudRadius * 0.7f + puffRadiusRange.y * 1.15f * (1f + boilAmount * 3f) + 2f;
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = -min;
        for (int i = 0; i < centers.Count; i++)
        {
            Vector2 reach = Vector2.one * puffReach * scales[i];
            min = Vector2.Min(min, centers[i] - reach);
            max = Vector2.Max(max, centers[i] + reach);
        }
        Vector2 mid = (min + max) * 0.5f;
        for (int i = 0; i < centers.Count; i++) centers[i] -= mid;
        Vector2 extent = (max - min) * 0.5f;

        // 2. Canvas big enough for all of it
        if (autoCanvasSize)
        {
            W = 2 * Mathf.CeilToInt(extent.x + canvasMargin);
            H = 2 * Mathf.CeilToInt(extent.y + canvasMargin);
        }
        else
        {
            W = canvasWidth;
            H = canvasHeight;
        }

        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = sortingLayer;
        sr.sortingOrder = 1000;

        tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point; // hard pixels, no blur
        tex.wrapMode = TextureWrapMode.Clamp;
        sprite = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        sr.sprite = sprite;

        label = new byte[W * H];
        pixels = new Color32[W * H];

        // 3. Build the puffs of every cloud
        for (int c = 0; c < centers.Count; c++)
        {
            var cloud = new Cloud
            {
                center = centers[c],
                scale = scales[c],
                churnDir = Random.value < 0.5f ? 1f : -1f
            };

            // Sunflower layout: even coverage, bigger puffs in the middle.
            for (int i = 0; i < puffsPerCloud; i++)
            {
                float k = (i + 0.5f) / puffsPerCloud;
                float r = Mathf.Sqrt(k) * cloudRadius * 0.7f * cloud.scale;
                float a = i * 2.39996f + c * 1.3f; // golden angle, offset per cloud
                cloud.puffs.Add(new Puff
                {
                    basePos = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r,
                    baseRadius = Random.Range(puffRadiusRange.x, puffRadiusRange.y) * Mathf.Lerp(1.15f, 0.85f, k) * cloud.scale
                });
            }
            clouds.Add(cloud);
        }

        nextWord = Random.Range(0.3f, wordInterval.y);
        StepFrame(0f);
    }

    void OnDestroy()
    {
        if (sprite != null) Destroy(sprite);
        if (tex != null) Destroy(tex);
    }

    void Update()
    {
        // Only redraw at the cartoon frame rate, holding each pose like a hand-drawn frame.
        float frameDt = 1f / Mathf.Max(1f, framesPerSecond);
        frameTimer += Time.deltaTime;
        int steps = Mathf.FloorToInt(frameTimer / frameDt);
        if (steps <= 0) return;
        float dt = steps * frameDt;
        frameTimer -= dt;
        StepFrame(dt);
    }

    void LateUpdate()
    {
        if (faceCamera && Camera.main != null)
            transform.rotation = Camera.main.transform.rotation;
    }

    /// <summary>Ends the fight with a final poof of dust, then destroys the object.</summary>
    public void Poof()
    {
        if (dying) return;
        dying = true;
        dieStart = clock;
        popOuts.Clear();
        foreach (var c in clouds)
            for (int i = 0; i < 10; i++) AddDust(c, i / 10f * Mathf.PI * 2f, 1.5f);
    }

    Cloud RandomCloud() => clouds[Random.Range(0, clouds.Count)];

    void StepFrame(float dt)
    {
        clock += dt;
        frameIndex++;

        life = clock < IntroTime ? EaseOutBack(clock / IntroTime) : 1f;
        if (!loop && !dying && clock >= duration) Poof();
        if (dying) life = Mathf.Max(0f, 1f - (clock - dieStart) / OutroTime);

        // Each cloud boils, churns and squashes on its own, in place
        foreach (var c in clouds)
        {
            float s = Random.Range(-squashAmount, squashAmount);
            Vector2 squash = new Vector2(1f + s, 1f - s) * life;
            Quaternion churn = Quaternion.Euler(0f, 0f, -churnSpeed * c.churnDir * dt);
            c.bound = 0f;
            foreach (var p in c.puffs)
            {
                p.basePos = churn * (Vector3)p.basePos;
                Vector2 jitter = Random.insideUnitCircle * boilAmount * p.baseRadius * 2f;
                p.pos = Vector2.Scale(p.basePos + jitter, squash);
                p.radius = p.baseRadius * (1f + Random.Range(-boilAmount, boilAmount)) * life;
                c.bound = Mathf.Max(c.bound, p.pos.magnitude + p.radius + 1f);
            }
        }

        if (!dying)
        {
            nextPopOut -= dt;
            if (nextPopOut <= 0f)
            {
                SpawnObject();
                if (clouds.Count > 1 && Random.value < 0.4f) SpawnObject();
                nextPopOut = Random.Range(popOutInterval.x, popOutInterval.y);
            }

            if (words)
            {
                nextWord -= dt;
                if (nextWord <= 0f)
                {
                    SpawnWord();
                    nextWord = Random.Range(wordInterval.x, wordInterval.y);
                }
            }

            if (spawnDust)
            {
                nextDust -= dt;
                if (nextDust <= 0f)
                {
                    AddDust(RandomCloud(), Random.Range(0f, Mathf.PI * 2f), 1f);
                    nextDust = Random.Range(dustInterval.x, dustInterval.y);
                }
            }
        }

        // Flying objects: outward + gravity + drag, tumbling in 90-degree steps
        float objDrag = Mathf.Pow(0.35f, dt);
        for (int i = popOuts.Count - 1; i >= 0; i--)
        {
            var o = popOuts[i];
            o.age += dt;
            if (o.age >= o.life) { popOuts.RemoveAt(i); continue; }
            if (o.isWord) continue;
            o.pos += o.vel * dt;
            o.vel.y -= gravity * dt;
            o.vel *= objDrag;
            if (tumble) o.rot += o.spinDir;
        }

        float dustDrag = Mathf.Pow(0.05f, dt);
        for (int i = dusts.Count - 1; i >= 0; i--)
        {
            var d = dusts[i];
            d.age += dt;
            if (d.age >= dustLifetime) { dusts.RemoveAt(i); continue; }
            d.pos += d.vel * dt;
            d.vel *= dustDrag;
        }

        if (dying && life <= 0f && dusts.Count == 0)
        {
            Destroy(gameObject);
            return;
        }

        Render();
    }

    void SpawnObject()
    {
        int flying = 0;
        foreach (var o in popOuts) if (!o.isWord) flying++;
        if (flying >= maxObjects) return;

        pool.Clear();
        if (stars) { pool.Add(BigStar); pool.Add(BigStar); pool.Add(Sparkle); }
        if (lightning) pool.Add(Bolt);
        if (symbols) { pool.Add(Hash); pool.Add(Bang); pool.Add(Spiral); }
        if (junk) { pool.Add(Bone); pool.Add(Tooth); pool.Add(Pan); }
        if (pool.Count == 0) return;

        var c = RandomCloud();
        float a = Random.Range(0f, Mathf.PI * 2f);
        Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        popOuts.Add(new PopOut
        {
            bitmap = pool[Random.Range(0, pool.Count)],
            pos = c.center + dir * cloudRadius * c.scale * 0.9f,
            vel = dir * Random.Range(objectSpeedRange.x, objectSpeedRange.y) + Vector2.up * 30f,
            life = objectLifetime * Random.Range(0.8f, 1.2f),
            rot = Random.Range(0, 4),
            spinDir = Random.value < 0.5f ? 1 : -1
        });
    }

    void SpawnWord()
    {
        if (wordList == null || wordList.Length == 0) return;
        foreach (var o in popOuts) if (o.isWord) return; // one word at a time

        var bmp = MakeWordBurst(wordList[Random.Range(0, wordList.Length)]);
        if (bmp == null) return;

        var c = RandomCloud();
        float a = Random.Range(30f, 150f) * Mathf.Deg2Rad; // above the cloud
        popOuts.Add(new PopOut
        {
            bitmap = bmp,
            pos = c.center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * cloudRadius * c.scale,
            life = wordLifetime,
            isWord = true
        });
    }

    void AddDust(Cloud c, float angle, float speedMul)
    {
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        dusts.Add(new Dust
        {
            pos = c.center + dir * cloudRadius * c.scale * 0.8f,
            vel = dir * Random.Range(dustSpeedRange.x, dustSpeedRange.y) * speedMul,
            radius = Random.Range(dustRadiusRange.x, dustRadiusRange.y)
        });
    }

    // ---------------- pixel rendering ----------------
    void Render()
    {
        int w = W, h = H;
        float halfW = w * 0.5f, halfH = h * 0.5f;
        System.Array.Clear(label, 0, label.Length);

        // 1. Fill: clouds (2 tones + optional dither) and dust
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float px = x + 0.5f - halfW, py = y + 0.5f - halfH;
            bool inside = false, lit = false, nearLit = false;

            if (life > 0f)
            {
                foreach (var c in clouds)
                {
                    float lx = px - c.center.x, ly = py - c.center.y;
                    if (lx * lx + ly * ly > c.bound * c.bound) continue; // pixel is nowhere near this cloud

                    foreach (var p in c.puffs)
                    {
                        float dx = lx - p.pos.x, dy = ly - p.pos.y;
                        if (dx * dx + dy * dy > p.radius * p.radius) continue;
                        inside = true;

                        float hx = lx - (p.pos.x + highlightOffset.x * life);
                        float hy = ly - (p.pos.y + highlightOffset.y * life);
                        float hr = p.radius * highlightSize;
                        float hd = hx * hx + hy * hy;
                        if (hd <= hr * hr) { lit = true; break; }
                        if (hd <= (hr + 1.6f) * (hr + 1.6f)) nearLit = true;
                    }
                    if (lit) break;
                }
            }

            byte v = EMPTY;
            if (inside)
            {
                bool ditherLit = dither && nearLit && ((x + y) & 1) == 0;
                v = (lit || ditherLit) ? LIGHT : SHADOW;
            }
            else
            {
                foreach (var d in dusts)
                {
                    float r = d.radius * (1f - d.age / dustLifetime);
                    float dx = px - d.pos.x, dy = py - d.pos.y;
                    if (dx * dx + dy * dy <= r * r) { v = LIGHT; break; }
                }
            }
            label[y * w + x] = v;
        }

        // 2. 1-pixel ink outline around the clouds and dust
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            if (label[y * w + x] != EMPTY) continue;
            if (Get(x - 1, y) > INK || Get(x + 1, y) > INK || Get(x, y - 1) > INK || Get(x, y + 1) > INK)
                label[y * w + x] = INK;
        }

        // 3. Flying objects, then words on top. Objects blink out at the end of their life.
        int ihalfW = w / 2, ihalfH = h / 2;
        for (int pass = 0; pass < 2; pass++)
        {
            foreach (var o in popOuts)
            {
                if (o.isWord != (pass == 1)) continue;
                float t = o.age / o.life;
                if (t > 0.75f && (frameIndex & 1) == 1) continue; // blink

                int cx = ihalfW + Mathf.RoundToInt(o.pos.x);
                int cy = ihalfH + Mathf.RoundToInt(o.pos.y);
                if (o.isWord) { cx += Random.Range(-1, 2); cy += Random.Range(-1, 2); } // shake
                DrawBitmap(o.bitmap, cx, cy, o.isWord ? 0 : o.rot);
            }
        }

        // 4. Labels -> colours -> texture
        palette[EMPTY] = new Color32(0, 0, 0, 0);
        palette[INK] = inkColor;
        palette[SHADOW] = shadowColor;
        palette[LIGHT] = lightColor;
        palette[YELLOW] = yellowColor;
        palette[RED] = redColor;
        palette[WHITE] = whiteColor;
        palette[GRAY] = grayColor;
        palette[DARK] = darkGrayColor;
        palette[BROWN] = brownColor;
        for (int i = 0; i < label.Length; i++) pixels[i] = palette[label[i]];
        tex.SetPixels32(pixels);
        tex.Apply(false);
    }

    void DrawBitmap(string[] bmp, int cx, int cy, int rot)
    {
        int h = bmp.Length, w = bmp[0].Length;
        rot = ((rot % 4) + 4) % 4;

        // pass 0: ink outline, pass 1: colour fill on top
        for (int pass = 0; pass < 2; pass++)
        for (int i = 0; i < h; i++)
        for (int j = 0; j < w; j++)
        {
            char ch = bmp[i][j];
            if (ch == '.') continue;

            int x = j - w / 2, y = h / 2 - i;
            for (int r = 0; r < rot; r++) { int t = x; x = -y; y = t; }
            x += cx; y += cy;

            if (pass == 0)
            {
                Set(x + 1, y, INK); Set(x - 1, y, INK);
                Set(x, y + 1, INK); Set(x, y - 1, INK);
            }
            else Set(x, y, ColorIndex(ch));
        }
    }

    static byte ColorIndex(char ch)
    {
        switch (ch)
        {
            case 'k': return INK;
            case 'r': return RED;
            case 'w': return WHITE;
            case 'g': return GRAY;
            case 'd': return DARK;
            case 'b': return BROWN;
            default: return YELLOW;
        }
    }

    // Builds a spiky yellow comic burst with red pixel letters in it.
    static string[] MakeWordBurst(string word)
    {
        var glyphs = new List<string[]>();
        foreach (char c in word.ToUpperInvariant())
            if (Font.TryGetValue(c, out var g)) glyphs.Add(g);
        if (glyphs.Count == 0) return null;

        int tw = glyphs.Count * 4 - 1, th = 5;
        float rxIn = tw * 0.5f + 2.5f, ryIn = th * 0.5f + 2.5f;
        float rxOut = rxIn + 3.5f, ryOut = ryIn + 3.5f;
        int W = Mathf.CeilToInt(rxOut * 2f) + 1, H = Mathf.CeilToInt(ryOut * 2f) + 1;

        const int spikes = 12;
        var poly = new Vector2[spikes * 2];
        for (int i = 0; i < poly.Length; i++)
        {
            float a = i * Mathf.PI * 2f / poly.Length + 0.13f;
            bool tip = i % 2 == 0;
            poly[i] = new Vector2(Mathf.Cos(a) * (tip ? rxOut : rxIn), Mathf.Sin(a) * (tip ? ryOut : ryIn));
        }

        var grid = new char[H, W];
        float ccx = (W - 1) * 0.5f, ccy = (H - 1) * 0.5f;
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
            grid[y, x] = InsidePolygon(new Vector2(x - ccx, y - ccy), poly) ? 'y' : '.';

        int sx = (W - tw) / 2, sy = (H - th) / 2;
        for (int gi = 0; gi < glyphs.Count; gi++)
        for (int r = 0; r < th; r++)
        for (int c = 0; c < 3; c++)
            if (glyphs[gi][r][c] == '#') grid[sy + r, sx + gi * 4 + c] = 'r';

        var rows = new string[H];
        var chars = new char[W];
        for (int y = 0; y < H; y++)
        {
            for (int x = 0; x < W; x++) chars[x] = grid[y, x];
            rows[y] = new string(chars);
        }
        return rows;
    }

    static bool InsidePolygon(Vector2 p, Vector2[] v)
    {
        bool inside = false;
        for (int i = 0, j = v.Length - 1; i < v.Length; j = i++)
        {
            if ((v[i].y > p.y) != (v[j].y > p.y) &&
                p.x < (v[j].x - v[i].x) * (p.y - v[i].y) / (v[j].y - v[i].y) + v[i].x)
                inside = !inside;
        }
        return inside;
    }

    byte Get(int x, int y)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return EMPTY;
        return label[y * W + x];
    }

    void Set(int x, int y, byte v)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return;
        label[y * W + x] = v;
    }

    static float EaseOutBack(float x)
    {
        x = Mathf.Clamp01(x);
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }
}
