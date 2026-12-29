// MEMEMAN Surfer — pembangun scene prosedural.
// Di Unity: menu Tools > MEMEMAN > Bangun Scene, lalu tekan Play.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SceneBuilder
{
    static Material Mat(Color c) { var m = new Material(Shader.Find("Standard")); m.color = c; return m; }
    static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 scale, Color c)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name; g.transform.SetParent(parent, false);
        g.transform.localPosition = pos; g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }
    static GameObject Ball(Transform parent, string name, Vector3 pos, float d, Color c)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        g.name = name; g.transform.SetParent(parent, false);
        g.transform.localPosition = pos; g.transform.localScale = Vector3.one * d;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    [MenuItem("Tools/MEMEMAN/Bangun Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.skybox = null;
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(0.65f, 0.9f, 0.85f);
        RenderSettings.fogStartDistance = 45f; RenderSettings.fogEndDistance = 130f;
        RenderSettings.ambientLight = new Color(0.55f, 0.6f, 0.62f);

        var sun = new GameObject("Matahari").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.25f;
        sun.color = new Color(1f, 0.9f, 0.75f); sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        var camGo = new GameObject("Main Camera");
        var cam = camGo.AddComponent<Camera>(); camGo.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.45f, 0.85f, 0.8f);
        cam.fieldOfView = 60f; cam.farClipPlane = 220f;
        camGo.transform.position = new Vector3(0f, 2.6f, -7.5f);
        camGo.AddComponent<AudioListener>();

        // ---- trek 3 jalur ----
        var track = new GameObject("Trek").transform;
        Box(track, "Tanah", new Vector3(0, -0.55f, 55), new Vector3(60, 1, 150), new Color(0.25f, 0.55f, 0.3f));
        for (int l = -1; l <= 1; l++)
        {
            Box(track, "Ballast", new Vector3(l * 2.2f, -0.06f, 55), new Vector3(2f, 0.12f, 150), new Color(0.35f, 0.33f, 0.3f));
            for (int s = -1; s <= 1; s += 2)
                Box(track, "Rel", new Vector3(l * 2.2f + s * 0.55f, 0.06f, 55), new Vector3(0.12f, 0.12f, 150), new Color(0.75f, 0.78f, 0.82f));
            for (int i = 0; i < 60; i++)
                Box(track, "Bantalan", new Vector3(l * 2.2f, 0.01f, -12 + i * 2.2f), new Vector3(1.7f, 0.07f, 0.42f), new Color(0.4f, 0.28f, 0.16f));
        }
        // gedung + pohon + tiang lampu di kedua sisi
        var rng = new System.Random(7);
        for (int i = 0; i < 26; i++)
        {
            float z = -8 + i * 5.4f;
            foreach (int s in new[] { -1, 1 })
            {
                float hgt = 5f + (float)rng.NextDouble() * 11f;
                var c = Color.HSVToRGB((float)rng.NextDouble(), 0.45f, 0.85f);
                Box(track, "Gedung", new Vector3(s * (9.5f + (float)rng.NextDouble() * 4f), hgt / 2f, z),
                    new Vector3(5f, hgt, 4.6f), c);
                Ball(track, "Pohon", new Vector3(s * 5.6f, 1.7f, z + 2.4f), 1.7f, new Color(0.15f, 0.6f, 0.25f));
                Box(track, "Batang", new Vector3(s * 5.6f, 0.6f, z + 2.4f), new Vector3(0.22f, 1.2f, 0.22f), new Color(0.4f, 0.28f, 0.16f));
                if (i % 3 == 0)
                {
                    Box(track, "TiangLampu", new Vector3(s * 4.4f, 2.4f, z), new Vector3(0.14f, 4.8f, 0.14f), Color.gray);
                    Ball(track, "Lampu", new Vector3(s * 4.4f, 4.9f, z), 0.42f, new Color(1f, 0.9f, 0.5f));
                }
            }
        }
        // gerbang tanda $MEMEMAN
        for (int i = 0; i < 4; i++)
        {
            float z = 18 + i * 30f;
            foreach (int s in new[] { -1, 1 })
                Box(track, "GerbangKaki", new Vector3(s * 4.2f, 2.6f, z), new Vector3(0.3f, 5.2f, 0.3f), new Color(0.05f, 0.5f, 0.45f));
            Box(track, "GerbangPapan", new Vector3(0, 5.4f, z), new Vector3(8.8f, 1.1f, 0.3f), new Color(0.05f, 0.75f, 0.65f));
        }

        // ---- karakter Meme Man (primitif: kostum navy, jubah biru langit, sepatu putih) ----
        var player = new GameObject("Mememan").transform;
        var navy = new Color(0.05f, 0.12f, 0.35f); var sky = new Color(0.35f, 0.65f, 1f);
        var skin = new Color(0.96f, 0.9f, 0.84f);
        Box(player, "Badan", new Vector3(0, 1.15f, 0), new Vector3(0.62f, 0.85f, 0.4f), navy);
        Box(player, "Sabuk", new Vector3(0, 0.78f, 0), new Vector3(0.64f, 0.14f, 0.42f), new Color(1f, 0.8f, 0.1f));
        Ball(player, "Kepala", new Vector3(0, 1.95f, 0), 0.72f, skin); // kepala botak meme
        Ball(player, "MataKiri", new Vector3(-0.14f, 2.0f, 0.32f), 0.09f, Color.black);
        Ball(player, "MataKanan", new Vector3(0.14f, 2.0f, 0.32f), 0.09f, Color.black);
        Transform Limb(string name, Vector3 pivot, Vector3 size, Color c, Color end)
        {
            var p = new GameObject(name).transform; p.SetParent(player, false); p.localPosition = pivot;
            Box(p, name + "Segmen", new Vector3(0, -size.y / 2f, 0), size, c);
            Box(p, name + "Ujung", new Vector3(0, -size.y - 0.07f, 0.05f),
                new Vector3(size.x + 0.06f, 0.16f, size.z + 0.16f), end);
            return p;
        }
        var legL = Limb("KakiKiri", new Vector3(-0.18f, 0.78f, 0), new Vector3(0.24f, 0.62f, 0.28f), navy, Color.white);
        var legR = Limb("KakiKanan", new Vector3(0.18f, 0.78f, 0), new Vector3(0.24f, 0.62f, 0.28f), navy, Color.white);
        var armL = Limb("TanganKiri", new Vector3(-0.42f, 1.45f, 0), new Vector3(0.2f, 0.58f, 0.24f), navy, Color.white);
        var armR = Limb("TanganKanan", new Vector3(0.42f, 1.45f, 0), new Vector3(0.2f, 0.58f, 0.24f), navy, Color.white);
        var capePivot = new GameObject("Jubah").transform;
        capePivot.SetParent(player, false); capePivot.localPosition = new Vector3(0, 1.55f, -0.24f);
        Box(capePivot, "JubahKain", new Vector3(0, -0.55f, -0.1f), new Vector3(0.78f, 1.15f, 0.06f), sky);
        Box(capePivot, "Emblem", new Vector3(0, -0.35f, -0.15f), new Vector3(0.34f, 0.34f, 0.03f), new Color(0.55f, 0.95f, 1f));

        var game = new GameObject("Game").AddComponent<Game>();
        game.player = player; game.cape = capePivot;
        game.legL = legL; game.legR = legR; game.armL = armL; game.armR = armR;
        game.cam = cam;

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Scene MEMEMAN selesai dibangun. Simpan (Ctrl+S) sebagai Assets/Scenes/Main.unity lalu tekan Play.");
    }
}
