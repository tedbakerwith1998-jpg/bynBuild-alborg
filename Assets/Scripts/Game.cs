using System.Collections.Generic;
using UnityEngine;

namespace AlBorg
{
    public class Game : MonoBehaviour
    {
        enum Phase { Menu, Playing, Over }

        class Piece
        {
            public Transform tr;
            public SpriteRenderer sr;
            public float centerX;
            public float width;
            public float bottom;
            public float height;
            public float Top { get { return bottom + height; } }
            public float Left { get { return centerX - width * 0.5f; } }
            public float Right { get { return centerX + width * 0.5f; } }
        }

        const float BlockHeight = 0.6f;
        const float BaseWidth = 3.0f;
        const float BaseSpeed = 1.9f;
        const float SpeedGain = 0.03f;
        const float MaxSpeed = 5.6f;
        const float PerfectTolerance = 0.09f;
        const float MinWidth = 0.5f;

        Camera cam;
        Transform world;
        Transform hud;

        readonly List<Piece> tower = new List<Piece>();
        readonly List<Piece> fallers = new List<Piece>();
        readonly List<float> fallerSpeed = new List<float>();

        Piece moving;
        Phase phase = Phase.Menu;
        int score;
        int best;
        float moveDir = 1f;
        float speed;
        float limit;
        float cameraY;
        float towerCenterX;
        float halfWidth;
        float halfHeight;
        float lastAspect = -1f;
        float perfectTimer;
        float overAt;

        SpriteRenderer bg;
        SpriteRenderer title;
        SpriteRenderer tagline;
        SpriteRenderer startLabel;
        SpriteRenderer overLabel;
        SpriteRenderer bestLabel;
        SpriteRenderer restartLabel;
        SpriteRenderer perfectLabel;
        SpriteRenderer dim;
        DigitRow scoreRow;
        DigitRow bestRow;

        void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            best = PlayerPrefs.GetInt("alborg.best", 0);

            cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                cam.transform.SetParent(transform, false);
            }
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.05f, 0.11f, 1f);
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            cam.transform.rotation = Quaternion.identity;
            cam.transform.position = new Vector3(0f, 0f, -10f);

            world = new GameObject("World").transform;
            hud = new GameObject("HUD").transform;
            hud.SetParent(cam.transform, false);
            hud.localPosition = new Vector3(0f, 0f, 1f);

            BuildBackdrop();
            BuildHud();
            Layout();
            ResetToMenu();
        }

        void BuildBackdrop()
        {
            bg = Art.NewSprite("Backdrop", hud,
                Art.Gradient(new Color(0.03f, 0.04f, 0.09f, 1f), new Color(0.16f, 0.11f, 0.28f, 1f)), -100);
            dim = Art.NewSprite("Dim", hud, Art.White, 50);
            dim.color = new Color(0.02f, 0.02f, 0.06f, 0.74f);
        }

        void BuildHud()
        {
            scoreRow = new DigitRow(hud, "Score", 0.46f, 60);
            bestRow = new DigitRow(hud, "BestValue", 0.34f, 60);
            title = Art.NewSprite("Title", hud, Art.Label("title"), 60);
            tagline = Art.NewSprite("Tagline", hud, Art.Label("tagline"), 60);
            startLabel = Art.NewSprite("Start", hud, Art.Label("start"), 60);
            overLabel = Art.NewSprite("Over", hud, Art.Label("over"), 60);
            bestLabel = Art.NewSprite("Best", hud, Art.Label("best"), 60);
            restartLabel = Art.NewSprite("Restart", hud, Art.Label("restart"), 60);
            perfectLabel = Art.NewSprite("Perfect", hud, Art.Label("perfect"), 61);
            perfectLabel.enabled = false;
        }

        void Layout()
        {
            lastAspect = cam.aspect;
            cam.orthographicSize = Mathf.Max(5f, 3.4f / Mathf.Max(cam.aspect, 0.1f));
            halfHeight = cam.orthographicSize;
            halfWidth = halfHeight * cam.aspect;

            Art.FitSize(bg, halfWidth * 2.3f, halfHeight * 2.3f);
            Art.FitSize(dim, halfWidth * 2.3f, halfHeight * 2.3f);

            float titleW = Mathf.Min(3.0f, halfWidth * 1.55f);
            Art.FitWidth(title, titleW);
            title.transform.localPosition = new Vector3(0f, halfHeight * 0.44f, 0f);

            Art.FitWidth(tagline, Mathf.Min(3.7f, halfWidth * 1.9f));
            tagline.transform.localPosition = new Vector3(0f, halfHeight * 0.44f - titleW * 0.62f - 0.32f, 0f);

            Art.FitWidth(startLabel, Mathf.Min(2.9f, halfWidth * 1.6f));
            startLabel.transform.localPosition = new Vector3(0f, -halfHeight * 0.6f, 0f);

            scoreRow.SetPosition(0f, halfHeight - 0.85f);

            Art.FitWidth(overLabel, Mathf.Min(3.3f, halfWidth * 1.8f));
            overLabel.transform.localPosition = new Vector3(0f, halfHeight * 0.34f, 0f);

            Art.FitWidth(bestLabel, Mathf.Min(1.0f, halfWidth * 0.6f));
            bestLabel.transform.localPosition = new Vector3(0f, halfHeight * 0.34f - 0.95f, 0f);
            bestRow.SetPosition(0f, halfHeight * 0.34f - 1.5f);

            Art.FitWidth(restartLabel, Mathf.Min(2.6f, halfWidth * 1.5f));
            restartLabel.transform.localPosition = new Vector3(0f, -halfHeight * 0.5f, 0f);

            Art.FitWidth(perfectLabel, Mathf.Min(1.4f, halfWidth * 0.8f));
            perfectLabel.transform.localPosition = new Vector3(0f, halfHeight * 0.08f, 0f);
        }

        void ResetToMenu()
        {
            ClearTower();
            phase = Phase.Menu;
            score = 0;
            towerCenterX = 0f;
            cameraY = -0.4f;
            cam.transform.position = new Vector3(0f, cameraY, -10f);
            scoreRow.Set(0);
            scoreRow.SetActive(false);
            ShowMenuTexts(true);
            ShowOverTexts(false);
        }

        void StartRun()
        {
            ClearTower();
            ShowMenuTexts(false);
            ShowOverTexts(false);
            score = 0;
            scoreRow.Set(0);
            scoreRow.SetActive(true);
            towerCenterX = 0f;
            cameraY = -0.4f;
            cam.transform.position = new Vector3(0f, cameraY, -10f);
            BuildBase();
            phase = Phase.Playing;
            SpawnMoving();
        }

        void BuildBase()
        {
            Piece p = NewPiece(0f, BaseWidth, 0f, 0);
            p.tr.name = "base";
            tower.Add(p);
        }

        Piece NewPiece(float centerX, float width, float bottom, int index)
        {
            Piece p = new Piece();
            p.centerX = centerX;
            p.width = width;
            p.bottom = bottom;
            p.height = BlockHeight;
            SpriteRenderer sr = Art.NewSprite("block", world, Art.Rounded, 10);
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.color = Palette(index);
            p.sr = sr;
            p.tr = sr.transform;
            Apply(p);
            return p;
        }

        static void Apply(Piece p)
        {
            p.sr.size = new Vector2(p.width, p.height);
            p.tr.position = new Vector3(p.centerX, p.bottom + p.height * 0.5f, 0f);
        }

        static Color Palette(int index)
        {
            float h = Mathf.Repeat(0.53f + index * 0.043f, 1f);
            return Color.HSVToRGB(h, 0.5f, 0.98f);
        }

        void SpawnMoving()
        {
            Piece top = tower[tower.Count - 1];
            moving = NewPiece(top.centerX, top.width, top.Top, score + 1);
            moving.tr.name = "moving";
            moving.sr.sortingOrder = 12;
            limit = Mathf.Min(halfWidth - moving.width * 0.5f - 0.2f, 2.7f);
            if (limit < 0.35f) limit = 0.35f;
            moving.centerX = towerCenterX - limit;
            Apply(moving);
            moveDir = 1f;
            speed = Mathf.Min(MaxSpeed, BaseSpeed + score * SpeedGain);
        }

        void UpdateMoving(float dt)
        {
            if (moving == null) return;
            moving.centerX += moveDir * speed * dt;
            if (moving.centerX > towerCenterX + limit)
            {
                moving.centerX = towerCenterX + limit;
                moveDir = -1f;
            }
            else if (moving.centerX < towerCenterX - limit)
            {
                moving.centerX = towerCenterX - limit;
                moveDir = 1f;
            }
            Apply(moving);
        }

        void Drop()
        {
            if (moving == null) return;
            Piece top = tower[tower.Count - 1];
            float l = Mathf.Max(moving.Left, top.Left);
            float r = Mathf.Min(moving.Right, top.Right);
            float overlap = r - l;

            if (overlap < MinWidth)
            {
                GameOver();
                return;
            }

            bool perfect = (moving.width - overlap) < PerfectTolerance;
            if (perfect)
            {
                l = top.Left;
                r = top.Right;
                overlap = top.width;
            }
            else
            {
                SpawnFaller(moving, l, r);
            }

            Piece placed = moving;
            placed.centerX = (l + r) * 0.5f;
            placed.width = overlap;
            placed.bottom = top.Top;
            placed.sr.sortingOrder = 10;
            placed.tr.name = "block_" + (score + 1);
            Apply(placed);
            tower.Add(placed);
            moving = null;

            score++;
            scoreRow.Set(score);
            towerCenterX = placed.centerX;

            if (perfect)
            {
                perfectTimer = 0.8f;
                perfectLabel.enabled = true;
            }
            SpawnMoving();
        }

        void SpawnFaller(Piece src, float l, float r)
        {
            float w = 0f;
            float cx = 0f;
            if (src.Left < l - 0.001f)
            {
                w = l - src.Left;
                cx = (src.Left + l) * 0.5f;
            }
            else if (src.Right > r + 0.001f)
            {
                w = src.Right - r;
                cx = (r + src.Right) * 0.5f;
            }
            if (w <= 0.02f) return;
            Piece f = NewPiece(cx, w, src.bottom, score);
            f.sr.sortingOrder = 8;
            f.tr.name = "cut";
            fallers.Add(f);
            fallerSpeed.Add(0.5f);
        }

        void UpdateFallers(float dt)
        {
            for (int i = fallers.Count - 1; i >= 0; i--)
            {
                Piece f = fallers[i];
                fallerSpeed[i] += 24f * dt;
                f.bottom -= fallerSpeed[i] * dt;
                f.tr.position = new Vector3(f.centerX, f.bottom + f.height * 0.5f, 0f);
                Color c = f.sr.color;
                c.a -= dt * 0.8f;
                f.sr.color = c;
                if (c.a <= 0f || f.Top < cam.transform.position.y - halfHeight - 2f)
                {
                    if (f.tr != null) Destroy(f.tr.gameObject);
                    fallers.RemoveAt(i);
                    fallerSpeed.RemoveAt(i);
                }
            }
        }

        void GameOver()
        {
            if (phase == Phase.Over) return;
            phase = Phase.Over;
            overAt = Time.unscaledTime;
            if (moving != null)
            {
                if (moving.tr != null) Destroy(moving.tr.gameObject);
                moving = null;
            }
            if (score > best)
            {
                best = score;
                PlayerPrefs.SetInt("alborg.best", best);
                PlayerPrefs.Save();
            }
            bestRow.Set(best);
            ShowOverTexts(true);
        }

        void Restart()
        {
            StartRun();
        }

        void ShowMenuTexts(bool on)
        {
            title.enabled = on;
            tagline.enabled = on;
            startLabel.enabled = on;
        }

        void ShowOverTexts(bool on)
        {
            overLabel.enabled = on;
            bestLabel.enabled = on;
            restartLabel.enabled = on;
            dim.enabled = on;
            bestRow.SetActive(on);
        }

        void ClearTower()
        {
            for (int i = 0; i < tower.Count; i++)
            {
                if (tower[i].tr != null) Destroy(tower[i].tr.gameObject);
            }
            tower.Clear();
            for (int i = 0; i < fallers.Count; i++)
            {
                if (fallers[i].tr != null) Destroy(fallers[i].tr.gameObject);
            }
            fallers.Clear();
            fallerSpeed.Clear();
            if (moving != null)
            {
                if (moving.tr != null) Destroy(moving.tr.gameObject);
                moving = null;
            }
        }

        void UpdateCamera(float dt)
        {
            if (tower.Count == 0) return;
            float topY = tower[tower.Count - 1].Top;
            float targetY = topY - halfHeight * 0.3f;
            cameraY = Mathf.Lerp(cameraY, targetY, 1f - Mathf.Exp(-3.5f * dt));
            float cx = Mathf.Lerp(cam.transform.position.x, towerCenterX, 1f - Mathf.Exp(-3f * dt));
            cam.transform.position = new Vector3(cx, cameraY, -10f);
        }

        void AnimateLabels()
        {
            float pulse = 0.55f + 0.45f * Mathf.PingPong(Time.unscaledTime * 1.3f, 1f);
            if (startLabel != null && startLabel.enabled)
            {
                Color c = startLabel.color;
                c.a = pulse;
                startLabel.color = c;
            }
            if (restartLabel != null && restartLabel.enabled)
            {
                Color c = restartLabel.color;
                c.a = pulse;
                restartLabel.color = c;
            }
        }

        static bool Tapped()
        {
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) return true;
            if (Input.GetMouseButtonDown(0)) return true;
            if (Input.GetKeyDown(KeyCode.Space)) return true;
            return false;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (Mathf.Abs(cam.aspect - lastAspect) > 0.01f) Layout();

            UpdateCamera(dt);
            UpdateFallers(dt);
            AnimateLabels();

            if (perfectTimer > 0f)
            {
                perfectTimer -= dt;
                if (perfectTimer <= 0f && perfectLabel != null) perfectLabel.enabled = false;
            }

            if (phase == Phase.Menu)
            {
                if (Tapped()) StartRun();
            }
            else if (phase == Phase.Playing)
            {
                UpdateMoving(dt);
                if (Tapped()) Drop();
            }
            else if (phase == Phase.Over)
            {
                if (Time.unscaledTime - overAt > 0.35f && Tapped()) Restart();
            }
        }
    }
}
