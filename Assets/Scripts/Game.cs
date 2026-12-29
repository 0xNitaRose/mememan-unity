// MEMEMAN Surfer — endless runner 3 jalur (Unity 2022.3 LTS)
// Dibuat oleh @0xNitaRose. Tema: Hold $MEMEMAN, Earn $STONK.
// Semua gameplay dalam satu file: player, spawner, kamera, HUD/menu (IMGUI).
using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    public Transform player;
    public Transform cape;
    public Transform legL, legR, armL, armR;
    public Camera cam;

    enum State { Menu, Play, Over }
    State state = State.Menu;
    int lane = 0;                 // -1,0,1
    float laneX = 0f, vy = 0f, py = 0f, rollT = 0f, speed = 12f, dist = 0f, score = 0f;
    int coins = 0, best = 0;
    float spawnT = 0f, runPhase = 0f, menuT = 0f;
    Vector2 touchStart; bool touching = false;
    readonly List<Transform> movers = new List<Transform>();
    readonly List<string> tags = new List<string>();
    GUIStyle big, mid, small, btn;

    static Material Mat(Color c) { var m = new Material(Shader.Find("Standard")); m.color = c; return m; }
    static readonly Color Navy = new Color(0.05f,0.12f,0.35f), Sky = new Color(0.35f,0.65f,1f),
        Teal = new Color(0.05f,0.75f,0.65f), Gold = new Color(1f,0.8f,0.1f),
        Red = new Color(0.85f,0.2f,0.2f), Green = new Color(0.15f,0.8f,0.3f);

    void Start()
    {
        best = PlayerPrefs.GetInt("best", 0);
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        if (state == State.Menu) { menuT += Time.deltaTime; IdleAnim(); return; }
        if (state != State.Play) return;
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        speed = Mathf.Min(28f, speed + dt * 0.35f);
        dist += speed * dt; score += speed * dt * 2f;
        InputSwipe();
        // lane: exp-damping cepat tapi mulus
        laneX = Mathf.Lerp(laneX, lane * 2.2f, 1f - Mathf.Exp(-14f * dt));
        // lompat / gravitasi
        if (py > 0f || vy > 0f) { vy -= 30f * dt; py = Mathf.Max(0f, py + vy * dt); if (py == 0f) vy = 0f; }
        if (rollT > 0f) rollT -= dt;
        runPhase += dt * speed * 0.9f;
        AnimPlayer(dt);
        MoveWorld(dt);
        SpawnTick(dt);
        // kamera mengikuti lembut
        var cp = new Vector3(laneX * 0.55f, 5.2f + py * 0.25f, -8.2f);
        cam.transform.position = Vector3.Lerp(cam.transform.position, cp, 1f - Mathf.Exp(-6f * dt));
        cam.transform.LookAt(new Vector3(laneX * 0.7f, 1.4f, 10f));
    }

    void IdleAnim()
    {
        if (player == null) return;
        player.position = new Vector3(0f, Mathf.Abs(Mathf.Sin(menuT * 2f)) * 0.08f, 0f);
        player.rotation = Quaternion.Euler(0f, Mathf.Sin(menuT * 0.6f) * 18f, 0f);
        if (cape != null) cape.localRotation = Quaternion.Euler(12f + Mathf.Sin(menuT * 3f) * 6f, 0f, 0f);
        cam.transform.position = new Vector3(Mathf.Sin(menuT * 0.3f) * 1.2f, 2.6f, -7.5f);
        cam.transform.LookAt(new Vector3(0f, 1.3f, 0f));
    }

    void AnimPlayer(float dt)
    {
        float bob = py > 0f ? 0f : Mathf.Abs(Mathf.Sin(runPhase)) * 0.12f;
        float squash = rollT > 0f ? 0.55f : 1f;
        player.position = new Vector3(laneX, py + bob, 0f);
        player.localScale = new Vector3(1f, squash, 1f);
        player.rotation = Quaternion.Euler(py > 0f ? -8f : 0f, 0f, (lane * 2.2f - laneX) * -6f);
        float swing = py > 0f ? 0.5f : Mathf.Sin(runPhase) * 55f;
        if (legL) legL.localRotation = Quaternion.Euler(swing, 0f, 0f);
        if (legR) legR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
        if (armL) armL.localRotation = Quaternion.Euler(-swing * 0.8f, 0f, 8f);
        if (armR) armR.localRotation = Quaternion.Euler(swing * 0.8f, 0f, -8f);
        if (cape) cape.localRotation = Quaternion.Euler(28f + speed * 0.7f + Mathf.Sin(runPhase * 2f) * 7f, 0f, (lane * 2.2f - laneX) * 10f);
    }

    void InputSwipe()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) lane = Mathf.Max(-1, lane - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) lane = Mathf.Min(1, lane + 1);
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) Jump();
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) Roll();
        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began) { touchStart = t.position; touching = true; }
            else if (touching && t.phase == TouchPhase.Moved)
            {
                Vector2 d = t.position - touchStart;
                if (d.magnitude > 40f)
                {
                    if (Mathf.Abs(d.x) > Mathf.Abs(d.y)) lane = Mathf.Clamp(lane + (d.x > 0 ? 1 : -1), -1, 1);
                    else if (d.y > 0) Jump(); else Roll();
                    touchStart = t.position; // berantai tanpa angkat jari
                }
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) touching = false;
        }
    }
    void Jump() { if (py <= 0.01f) { vy = 11.5f; py = 0.01f; rollT = 0f; } }
    void Roll() { if (py > 0.01f) vy = -22f; rollT = 0.55f; }

    // ---------- dunia bergerak (treadmill: player diam, dunia datang) ----------
    GameObject Box(string tag, Vector3 pos, Vector3 scale, Color c)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.transform.position = pos; g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c);
        Destroy(g.GetComponent<Collider>());
        movers.Add(g.transform); tags.Add(tag);
        return g;
    }
    void SpawnTick(float dt)
    {
        spawnT -= dt;
        if (spawnT > 0f) return;
        spawnT = Mathf.Max(0.55f, 26f / speed) * Random.Range(0.8f, 1.25f);
        int free = Random.Range(-1, 2);
        for (int l = -1; l <= 1; l++)
        {
            if (l == free) { CoinLine(l); continue; }
            float r = Random.value;
            if (r < 0.45f) Train(l);
            else if (r < 0.72f) Box("low", new Vector3(l * 2.2f, 0.45f, 95f), new Vector3(1.9f, 0.9f, 0.5f), Red);       // lompat
            else Box("high", new Vector3(l * 2.2f, 1.75f, 95f), new Vector3(1.9f, 0.7f, 0.5f), Teal);                    // roll
        }
    }
    void Train(int l)
    {
        float len = Random.Range(14f, 26f);
        Color c = new[] { Teal, Red, Green, new Color(0.95f,0.75f,0.15f) }[Random.Range(0, 4)];
        var body = Box("train", new Vector3(l * 2.2f, 1.7f, 95f + len / 2f), new Vector3(2f, 3.4f, len), c);
        var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.transform.SetParent(body.transform, false);
        roof.transform.localPosition = new Vector3(0f, 0.53f, 0f);
        roof.transform.localScale = new Vector3(0.92f, 0.06f, 0.98f);
        roof.GetComponent<Renderer>().sharedMaterial = Mat(Color.gray);
        Destroy(roof.GetComponent<Collider>());
        for (int i = 0; i < 5; i++) // koin di atap
            Coin(new Vector3(l * 2.2f, 3.9f, 97f + i * 2.2f));
    }
    void CoinLine(int l) { for (int i = 0; i < 6; i++) Coin(new Vector3(l * 2.2f, 0.9f, 92f + i * 1.7f)); }
    void Coin(Vector3 pos)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.transform.position = pos; g.transform.localScale = new Vector3(0.75f, 0.06f, 0.75f);
        g.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        g.GetComponent<Renderer>().sharedMaterial = Mat(Gold);
        Destroy(g.GetComponent<Collider>());
        movers.Add(g.transform); tags.Add("coin");
    }
    void MoveWorld(float dt)
    {
        for (int i = movers.Count - 1; i >= 0; i--)
        {
            var m = movers[i]; if (m == null) { movers.RemoveAt(i); tags.RemoveAt(i); continue; }
            m.position += Vector3.back * speed * dt;
            if (tags[i] == "coin") m.Rotate(0f, 0f, 240f * dt, Space.Self);
            float half = tags[i] == "train" ? m.localScale.z / 2f : 0.4f;
            bool near = Mathf.Abs(m.position.z) < half + 0.35f && Mathf.Abs(m.position.x - laneX) < 0.95f;
            if (near)
            {
                if (tags[i] == "coin" && Mathf.Abs(m.position.y - (py + 0.9f)) < 1.1f)
                { coins++; score += 25f; Destroy(m.gameObject); movers.RemoveAt(i); tags.RemoveAt(i); continue; }
                if (tags[i] == "low" && py < 0.75f) return GameOver();
                if (tags[i] == "high" && rollT <= 0f && py < 1.6f) return GameOver();
                if (tags[i] == "train" && py < 3.2f) return GameOver();
            }
            if (m.position.z < -18f) { Destroy(m.gameObject); movers.RemoveAt(i); tags.RemoveAt(i); }
        }
    }
    void GameOver()
    {
        state = State.Over;
        if ((int)score > best) { best = (int)score; PlayerPrefs.SetInt("best", best); }
    }
    void ResetRun()
    {
        foreach (var m in movers) if (m != null) Destroy(m.gameObject);
        movers.Clear(); tags.Clear();
        lane = 0; laneX = 0f; py = 0f; vy = 0f; rollT = 0f;
        speed = 12f; dist = 0f; score = 0f; coins = 0; spawnT = 0.6f;
        player.rotation = Quaternion.identity; player.localScale = Vector3.one;
        state = State.Play;
    }

    // ---------- HUD / menu ----------
    void Styles()
    {
        if (big != null) return;
        big = new GUIStyle(GUI.skin.label) { fontSize = 54, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        big.normal.textColor = Color.white;
        mid = new GUIStyle(big) { fontSize = 26 };
        small = new GUIStyle(big) { fontSize = 18 };
        btn = new GUIStyle(GUI.skin.button) { fontSize = 34, fontStyle = FontStyle.Bold };
    }
    void OnGUI()
    {
        Styles();
        float w = Screen.width, h = Screen.height;
        if (state == State.Menu)
        {
            GUI.Label(new Rect(0, h * 0.06f, w, 70), "MEMEMAN SURFER", big);
            GUI.Label(new Rect(0, h * 0.06f + 66, w, 40), "Hold $MEMEMAN · Earn $STONK 📈 +46.75%", mid);
            if (GUI.Button(new Rect(w / 2 - 140, h * 0.68f, 280, 84), "▶ MAIN!", btn)) ResetRun();
            GUI.Label(new Rect(0, h * 0.82f, w, 60),
                "Swipe / panah: pindah jalur · lompat · berguling\nSkor terbaik: " + best + "   ·   Dibuat oleh @0xNitaRose", small);
        }
        else if (state == State.Play)
        {
            GUI.Label(new Rect(w - 320, 12, 300, 44), "SKOR " + (int)score, mid);
            GUI.Label(new Rect(w - 320, 54, 300, 36), "🪙 $STONK " + coins + "   " + (int)dist + "m", small);
            if (GUI.Button(new Rect(16, 16, 64, 64), "⏸", btn)) state = State.Menu;
        }
        else
        {
            GUI.Label(new Rect(0, h * 0.22f, w, 70), "TERTANGKAP!", big);
            GUI.Label(new Rect(0, h * 0.22f + 76, w, 90),
                "Skor " + (int)score + "  ·  🪙 " + coins + "  ·  " + (int)dist + "m\nTerbaik: " + best, mid);
            if (GUI.Button(new Rect(w / 2 - 140, h * 0.58f, 280, 84), "↻ LAGI!", btn)) ResetRun();
            if (GUI.Button(new Rect(w / 2 - 140, h * 0.58f + 100, 280, 64), "MENU", btn)) state = State.Menu;
        }
    }
}
