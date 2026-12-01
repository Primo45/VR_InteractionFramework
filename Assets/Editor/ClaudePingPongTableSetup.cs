// Scene_06_SelectPingPong: build a table, pile the 105 ping-pong balls by colour (7 piles) with Thai colour signs,
// make every ball grabbable (VRIF), add a clear jar with a "drop here" arrow + text and a "หยิบใหม่" reset button.
// Menu: Tools > Claude > Setup PingPong Table + Jar   (re-running rebuilds the table group; balls are re-placed)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BNG;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public static class ClaudePingPongTableSetup
{
    const string RootName = "PingPongTable_Setup";
    const string Dir = "Assets/PingPongTable";
    const string TexDir = Dir + "/Textures";
    const string MatDir = Dir + "/Materials";

    static readonly string[] Order = { "White", "LightGreen", "DarkGreen", "Yellow", "Orange", "Red", "Black" };

    static Transform root;

    // average colour of each ball's base-colour texture (M_PingPong_*: _Color is white, colour comes from the texture)
    static readonly Dictionary<string, Color> BallColor = new Dictionary<string, Color> {
        { "White",      new Color(0.961f, 0.965f, 0.942f) },
        { "LightGreen", new Color(0.588f, 0.874f, 0.462f) },
        { "DarkGreen",  new Color(0.066f, 0.407f, 0.207f) },
        { "Yellow",     new Color(0.989f, 0.856f, 0.138f) },
        { "Orange",     new Color(0.995f, 0.501f, 0.070f) },
        { "Red",        new Color(0.840f, 0.114f, 0.134f) },
        { "Black",      new Color(0.101f, 0.101f, 0.109f) },
    };

    [MenuItem("Tools/Claude/Setup PingPong Table + Jar")]
    public static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("SelectPingPong")) { if (!EditorUtility.DisplayDialog("PingPong", "ซีนที่เปิดอยู่คือ " + scene.name + "\nทำต่อหรือไม่?", "ทำต่อ", "ยกเลิก")) return; }
        EditorSceneManager.SaveScene(scene);
        string bak = scene.path.Replace(".unity", "_backup_before_pingpong_table.unity");
        if (!File.Exists(bak)) AssetDatabase.CopyAsset(scene.path, bak);

        PrepareTextures();
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder(Dir, "Materials");

        // ---------- find balls ----------
        var rx = new Regex(@"^PingPong_(White|LightGreen|DarkGreen|Yellow|Orange|Red|Black)_\d+$");
        var balls = Resources.FindObjectsOfTypeAll<Transform>()
            .Where(t => t.gameObject.scene == scene && rx.IsMatch(t.name))
            .OrderBy(t => t.name).ToList();
        if (balls.Count == 0) { Debug.LogError("[PingPongTable] ไม่พบลูกปิงปอง (PingPong_<Color>_NN)"); return; }
        foreach (var b in balls)
            for (var t = b; t != null; t = t.parent) if (!t.gameObject.activeSelf) { Undo.RecordObject(t.gameObject, "show"); t.gameObject.SetActive(true); }
        var byColor = Order.ToDictionary(c => c, c => balls.Where(b => rx.Match(b.name).Groups[1].Value == c).ToList());
        float D = balls.Select(b => b.GetComponent<Renderer>()).Where(r => r).Select(r => r.bounds.size.x).OrderBy(x => x).ElementAt(balls.Count / 2);
        if (D <= 0.001f || D > 0.2f) D = 0.04f;
        Debug.Log($"[PingPongTable] balls: {balls.Count}, diameter {D:F3} m");

        // ---------- table placement (in front of the XR rig, toward the old ball grid) ----------
        var roots = scene.GetRootGameObjects();
        var rig = roots.FirstOrDefault(g => g.name.Contains("XR Rig")) ?? roots.FirstOrDefault(g => g.name.ToLower().Contains("rig"));
        Vector3 rigPos = rig ? rig.transform.position : Vector3.zero;
        Vector3 ballCenter = balls.Aggregate(Vector3.zero, (a, b) => a + b.position) / balls.Count;
        Vector3 fwd = ballCenter - rigPos; fwd.y = 0;
        if (fwd.sqrMagnitude < 0.01f) { fwd = rig ? rig.transform.forward : Vector3.forward; fwd.y = 0; }
        fwd.Normalize();
        Vector3 tablePos = rigPos + fwd * 0.85f;
        Physics.SyncTransforms();
        var floorCol = roots.FirstOrDefault(g => g.name == "CozyRoom_FloorCollider");
        float floorY = floorCol && floorCol.GetComponent<Collider>() ? floorCol.GetComponent<Collider>().bounds.max.y : FloorAt(tablePos, rigPos.y, balls);
        Debug.Log($"[PingPongTable] rig {rigPos}, floor y {floorY:F3}");
        tablePos.y = floorY;

        var old = roots.FirstOrDefault(g => g.name == RootName);
        if (old) Undo.DestroyObjectImmediate(old);
        roots = scene.GetRootGameObjects();
        var rootGo = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(rootGo, "PingPong table");
        root = rootGo.transform;
        root.SetPositionAndRotation(tablePos, Quaternion.LookRotation(fwd, Vector3.up));

        // ---------- materials ----------
        var matWood  = Mat("Mat_TableWood",  new Color(0.80f, 0.63f, 0.44f), 0.25f);
        var matLeg   = Mat("Mat_TableLeg",   new Color(0.93f, 0.92f, 0.90f), 0.35f);
        var matTray  = Mat("Mat_Tray",       new Color(0.95f, 0.95f, 0.94f), 0.45f);
        var matFrame = Mat("Mat_SignFrame",  new Color(0.30f, 0.30f, 0.32f), 0.3f);
        var matArrow = Mat("Mat_HintArrow",  new Color(1.00f, 0.80f, 0.05f), 0.5f);
        matArrow.EnableKeyword("_EMISSION"); matArrow.SetColor("_EmissionColor", new Color(1f, 0.7f, 0.0f) * 0.9f);
        var matGlass = GlassMat();

        // ---------- table ----------
        float sp = Mathf.Max(0.22f, 3f * D + 0.05f);          // spacing between colour piles
        float TW = 7f * sp + 0.18f, TD = 0.72f, TH = 0.76f, TT = 0.04f;
        float top = TH;
        var table = Child(root, "Table");
        Box(table, "Top", new Vector3(0, TH - TT / 2, 0), new Vector3(TW, TT, TD), matWood, true);
        foreach (var sx in new[] { -1, 1 }) foreach (var sz in new[] { -1, 1 })
            Box(table, "Leg", new Vector3(sx * (TW / 2 - 0.06f), (TH - TT) / 2, sz * (TD / 2 - 0.06f)), new Vector3(0.05f, TH - TT, 0.05f), matLeg, true);
        Box(table, "Rail_Back", new Vector3(0, TH - TT - 0.04f, TD / 2 - 0.06f), new Vector3(TW - 0.12f, 0.06f, 0.02f), matLeg, false);

        // ---------- piles + signs ----------
        float inW = 3f * D + 0.012f, inD = 4f * D + 0.012f, wallH = 0.6f * D, wt = 0.006f;
        float rowZ = 0.15f;                                     // pile row toward the far side of the table
        var piles = Child(root, "ColorPiles");
        for (int i = 0; i < 7; i++)
        {
            string c = Order[i];
            float x = (i - 3) * sp;
            var pile = Child(piles, "Pile_" + c);
            pile.localPosition = new Vector3(x, top, rowZ);

            // tray
            Box(pile, "Tray_Base", new Vector3(0, 0.003f, 0), new Vector3(inW + 2 * wt, 0.006f, inD + 2 * wt), matTray, true);
            Box(pile, "Tray_Wall_F", new Vector3(0, wallH / 2, -(inD + wt) / 2), new Vector3(inW + 2 * wt, wallH, wt), matTray, true);
            Box(pile, "Tray_Wall_B", new Vector3(0, wallH / 2, (inD + wt) / 2), new Vector3(inW + 2 * wt, wallH, wt), matTray, true);
            Box(pile, "Tray_Wall_L", new Vector3(-(inW + wt) / 2, wallH / 2, 0), new Vector3(wt, wallH, inD), matTray, true);
            Box(pile, "Tray_Wall_R", new Vector3((inW + wt) / 2, wallH / 2, 0), new Vector3(wt, wallH, inD), matTray, true);

            // balls: 3 (across) x 4 (deep) base layer + 3 balls resting in the hollows on top
            var list = byColor[c];
            Material ballMat = null;
            var slots = new List<Vector3>();
            for (int r = 0; r < 4; r++) for (int k = 0; k < 3; k++)
                slots.Add(new Vector3((k - 1f) * D, 0.006f + D / 2, (r - 1.5f) * D));
            float lift = 0.006f + D / 2 + D * 0.7071f;
            slots.Add(new Vector3(-0.5f * D, lift, -1f * D));
            slots.Add(new Vector3(0.5f * D, lift, 0f));
            slots.Add(new Vector3(-0.5f * D, lift, 1f * D));
            for (int j = 0; j < 4; j++) slots.Add(new Vector3(0.5f * D, lift, (j % 2 == 0 ? -1f : 1f) * D));   // spare, if a colour has >15 balls
            for (int j = 0; j < list.Count; j++)
            {
                var b = list[j];
                Vector3 local = j < slots.Count ? slots[j] : new Vector3(0, lift + D * (1 + j - slots.Count), 0);
                Undo.RecordObject(b, "ball");
                b.position = pile.TransformPoint(local);
                b.rotation = Quaternion.Euler(Random.Range(0, 360f), Random.Range(0, 360f), 0);
                SetupBall(b.gameObject, c);
                for (var t = b; t != null; t = t.parent) if (!t.gameObject.activeSelf) { Undo.RecordObject(t.gameObject, "show"); t.gameObject.SetActive(true); }
                if (ballMat == null) { var rr = b.GetComponent<Renderer>(); if (rr) ballMat = rr.sharedMaterial; }
            }

            // sign above the pile, colour = ball colour
            Color col = BallColor[c];
            float sw = sp - 0.025f, sh = sw * 0.8f;
            var post = Box(pile, "Sign_Post", new Vector3(0, 0.05f, inD / 2 + wt + 0.012f), new Vector3(0.012f, 0.10f, 0.012f), matFrame, false);
            var sign = Child(pile, "Sign_" + c);
            sign.localPosition = new Vector3(0, 0.10f + sh / 2, inD / 2 + wt + 0.012f);
            sign.localRotation = Quaternion.Euler(-12f, 0, 0);                               // lean back toward the player
            Box(sign, "Frame", new Vector3(0, 0, 0.004f), new Vector3(sw + 0.012f, sh + 0.012f, 0.004f), matFrame, false);
            Box(sign, "Panel", Vector3.zero, new Vector3(sw, sh, 0.004f), Mat("Mat_Sign_" + c, col, 0.15f), false);
            Quad(sign, "Text", new Vector3(0, 0, -0.0025f), new Vector2(sw * 0.96f, sh * 0.96f), TextMat("Mat_SignText_" + c, TexDir + "/Sign_" + c + ".png"));
        }

        // ---------- jar ----------
        float jR = Mathf.Max(0.07f, 1.8f * D), jH = Mathf.Max(0.18f, 3.2f * D), jT = 0.006f;
        var jar = Child(root, "Jar_Clear");
        jar.localPosition = new Vector3(0f, top, -0.15f);
        var jarVis = new GameObject("Jar_Glass", typeof(MeshFilter), typeof(MeshRenderer));
        Undo.RegisterCreatedObjectUndo(jarVis, "jar");
        jarVis.transform.SetParent(jar, false);
        jarVis.GetComponent<MeshFilter>().sharedMesh = JarMesh(jR, jH, jT);
        var jmr = jarVis.GetComponent<MeshRenderer>(); jmr.sharedMaterial = matGlass; jmr.shadowCastingMode = ShadowCastingMode.Off;
        var colGo = Child(jar, "Jar_Colliders");
        Box(colGo, "Bottom", new Vector3(0, jT / 2, 0), new Vector3(jR * 1.8f, jT, jR * 1.8f), null, true);
        const int N = 16;
        float seg = 2f * Mathf.PI * jR / N * 1.15f;
        for (int k = 0; k < N; k++)
        {
            float a = k * 360f / N;
            var w = Box(colGo, "Wall_" + k, Quaternion.Euler(0, a, 0) * new Vector3(0, jH / 2, jR - jT / 2), new Vector3(seg, jH, jT * 1.6f), null, true);
            w.localRotation = Quaternion.Euler(0, a, 0);
        }
        var trig = Undo.AddComponent<BoxCollider>(jar.gameObject);
        trig.isTrigger = true; trig.center = new Vector3(0, jH * 0.45f, 0); trig.size = new Vector3(jR * 1.35f, jH * 0.85f, jR * 1.35f);
        var ctrl = Undo.AddComponent<PingPongJarController>(jar.gameObject);
        ctrl.selector = Object.FindObjectsOfType<PingPongSelector>(true).FirstOrDefault();

        // hint: arrow pointing down + "ปิงปองลงโหลนี้"
        var hint = Child(jar, "Hint_DropHere");
        hint.localPosition = new Vector3(0, jH, 0);
        var arrow = Child(hint, "Arrow");
        arrow.localPosition = new Vector3(0, 0.04f, 0);
        var head = new GameObject("Head", typeof(MeshFilter), typeof(MeshRenderer));
        Undo.RegisterCreatedObjectUndo(head, "arrow");
        head.transform.SetParent(arrow, false);
        head.GetComponent<MeshFilter>().sharedMesh = ConeMesh(0.04f, 0.055f, 12);
        head.GetComponent<MeshRenderer>().sharedMaterial = matArrow;
        var shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Undo.RegisterCreatedObjectUndo(shaft, "shaft");
        Object.DestroyImmediate(shaft.GetComponent<Collider>());
        shaft.name = "Shaft"; shaft.transform.SetParent(arrow, false);
        shaft.transform.localPosition = new Vector3(0, 0.055f + 0.04f, 0);
        shaft.transform.localScale = new Vector3(0.022f, 0.04f, 0.022f);
        shaft.GetComponent<MeshRenderer>().sharedMaterial = matArrow;
        var label = Quad(hint, "Text_DropHere", new Vector3(0, 0.205f, 0), new Vector2(0.30f, 0.055f), TextMat("Mat_HintText", TexDir + "/Hint_DropHere.png"));
        ctrl.indicatorRoot = hint.gameObject; ctrl.arrow = arrow; ctrl.hintLabel = label;
        hint.gameObject.SetActive(false);

        // ---------- "หยิบใหม่" button (pointer click or finger poke) ----------
        var stand = Child(root, "Button_PickAgain");
        stand.localPosition = new Vector3(0.30f, top, -0.17f);
        Box(stand, "Base", new Vector3(0, 0.02f, 0.01f), new Vector3(0.18f, 0.04f, 0.07f), matFrame, true);
        var canvasGo = new GameObject("Canvas_PickAgain", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(canvasGo, "canvas");
        canvasGo.transform.SetParent(stand, false);
        var canvas = canvasGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
        canvasGo.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 4;
        canvasGo.AddComponent<GraphicRaycaster>();
        canvasGo.AddComponent<VRCanvas>();
        var crt = (RectTransform)canvasGo.transform;
        crt.sizeDelta = new Vector2(640, 240);
        crt.localScale = Vector3.one * 0.00025f;
        crt.localPosition = new Vector3(0, 0.04f + 0.03f, 0.0f);
        crt.localRotation = Quaternion.Euler(35f, 0, 0);                                       // tilted up toward the player
        var btnGo = new GameObject("Btn_PickAgain", typeof(RectTransform), typeof(Image), typeof(UnityEngine.UI.Button));
        btnGo.transform.SetParent(canvasGo.transform, false);
        var brt = (RectTransform)btnGo.transform; brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.offsetMin = brt.offsetMax = Vector2.zero;
        btnGo.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>(TexDir + "/Button_PickAgain.png");
        var btn = btnGo.GetComponent<UnityEngine.UI.Button>();
        btn.navigation = new Navigation { mode = Navigation.Mode.None };
        var cb = btn.colors; cb.highlightedColor = new Color(0.85f, 0.92f, 1f); cb.pressedColor = new Color(0.7f, 0.8f, 0.95f); btn.colors = cb;
        UnityEventTools.AddPersistentListener(btn.onClick, ctrl.ResetJar);
        var poke = new GameObject("PokeCollider", typeof(RectTransform));
        poke.transform.SetParent(btnGo.transform, false);
        var pbc = poke.AddComponent<BoxCollider>(); pbc.isTrigger = true; pbc.size = new Vector3(640, 240, 60); pbc.center = new Vector3(0, 0, -30);
        var ubc = poke.AddComponent<UIButtonCollider>(); ubc.CanBeHeldDown = false; ubc.PressedInZValue = 20f;

        // ---------- tidy up ----------
        foreach (var g in roots.Where(g => g.name == "PingPong7Colors_Props"))
        {
            // old props that now sit inside the table footprint are hidden (kept in the scene)
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                if (rx.IsMatch(r.name) || r.GetComponentInParent<PingPongBallItem>() != null) continue;   // never hide the balls
                Vector3 lp = root.InverseTransformPoint(r.bounds.center);
                if (Mathf.Abs(lp.x) < TW / 2 + 0.15f && Mathf.Abs(lp.z) < TD / 2 + 0.15f) { Undo.RecordObject(r.gameObject, "hide"); r.gameObject.SetActive(false); Debug.Log("[PingPongTable] hid overlapping prop " + r.name); }
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = rootGo;
        SceneView.lastActiveSceneView?.FrameSelected();
        Debug.Log($"[PingPongTable] DONE — table at {tablePos}, {balls.Count} balls grabbable, jar + button ready. Backup: {bak}");
    }

    // ---------------- ball setup ----------------
    static PhysicsMaterial ballPhys;
    static void SetupBall(GameObject b, string color)
    {
        if (ballPhys == null)
        {
            string p = MatDir + "/PingPongBall.physicMaterial";
            ballPhys = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(p);
            if (ballPhys == null) { ballPhys = new PhysicsMaterial("PingPongBall") { bounciness = 0.45f, dynamicFriction = 0.4f, staticFriction = 0.5f, bounceCombine = PhysicsMaterialCombine.Average }; AssetDatabase.CreateAsset(ballPhys, p); }
        }
        b.tag = "PingPongBall";
        b.layer = LayerMask.NameToLayer("Grabbable") >= 0 ? LayerMask.NameToLayer("Grabbable") : 0;
        GameObjectUtility.SetStaticEditorFlags(b, 0);
        var sc = GetOrAdd<SphereCollider>(b);
        sc.isTrigger = false; sc.sharedMaterial = ballPhys;
        var rb = GetOrAdd<Rigidbody>(b);
        rb.mass = 0.03f; rb.linearDamping = 0.3f; rb.angularDamping = 0.5f; rb.useGravity = true;
        rb.isKinematic = true;                                       // piles stay put until picked up
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        var g = GetOrAdd<Grabbable>(b);
        g.GrabPhysics = GrabPhysics.Kinematic;
        g.GrabMechanic = GrabType.Precise;
        g.RemoteGrabbable = true; g.RemoteGrabDistance = 1.5f;
        g.ThrowForceMultiplier = 1f;
        g.ForceDisableKinematicOnDrop = true;                        // falls into the jar after release
        g.CanBeSnappedToSnapZone = false;
        var item = GetOrAdd<PingPongBallItem>(b);
        item.color = (PingPongSelector.PingPongColor)System.Enum.Parse(typeof(PingPongSelector.PingPongColor), color);
        EditorUtility.SetDirty(b);
    }

    // ---------------- helpers ----------------
    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : Undo.AddComponent<T>(go);
    }

    static float FloorAt(Vector3 p, float fallback, List<Transform> balls)
    {
        Physics.SyncTransforms();
        var hits = Physics.RaycastAll(p + Vector3.up * 2f, Vector3.down, 6f, ~0, QueryTriggerInteraction.Ignore)
            .Where(h => !balls.Contains(h.collider.transform) && h.normal.y > 0.8f)
            .OrderBy(h => h.distance).ToList();
        // the lowest wide surface below head height = floor
        var floor = hits.Where(h => h.point.y < fallback + 0.3f).OrderBy(h => h.distance).FirstOrDefault();
        return floor.collider != null ? floor.point.y : fallback;
    }

    static Transform Child(Transform parent, string name)
    {
        var g = new GameObject(name); Undo.RegisterCreatedObjectUndo(g, name);
        g.transform.SetParent(parent, false); return g.transform;
    }

    static Transform Box(Transform parent, string name, Vector3 lp, Vector3 size, Material m, bool collider)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Undo.RegisterCreatedObjectUndo(g, name);
        g.name = name; g.transform.SetParent(parent, false);
        g.transform.localPosition = lp; g.transform.localScale = size;
        if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
        if (m == null) Object.DestroyImmediate(g.GetComponent<MeshRenderer>()); else g.GetComponent<MeshRenderer>().sharedMaterial = m;
        if (m == null) Object.DestroyImmediate(g.GetComponent<MeshFilter>());
        return g.transform;
    }

    static Transform Quad(Transform parent, string name, Vector3 lp, Vector2 size, Material m)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Quad); Undo.RegisterCreatedObjectUndo(g, name);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.name = name; g.transform.SetParent(parent, false);
        g.transform.localPosition = lp; g.transform.localScale = new Vector3(size.x, size.y, 1);
        var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
        return g.transform;
    }

    static Material Mat(string name, Color c, float smooth)
    {
        string p = MatDir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (m == null) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, p); }
        m.color = c; m.SetFloat("_Glossiness", smooth);
        EditorUtility.SetDirty(m); return m;
    }

    static Material TextMat(string name, string texPath)
    {
        string p = MatDir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (m == null) { m = new Material(Shader.Find("Unlit/Transparent")); AssetDatabase.CreateAsset(m, p); }
        m.shader = Shader.Find("Unlit/Transparent");
        m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        EditorUtility.SetDirty(m); return m;
    }

    static Material GlassMat()
    {
        var m = Mat("Mat_JarGlass", new Color(0.85f, 0.95f, 1f, 0.22f), 0.95f);
        m.SetFloat("_Mode", 3f);                                   // Standard shader: Transparent
        m.SetInt("_SrcBlend", (int)BlendMode.One);
        m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON"); m.DisableKeyword("_ALPHABLEND_ON"); m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        m.SetFloat("_Metallic", 0.1f);
        m.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(m); return m;
    }

    static void PrepareTextures()
    {
        AssetDatabase.Refresh();
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TexDir }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            var ti = AssetImporter.GetAtPath(p) as TextureImporter; if (ti == null) continue;
            bool isBtn = p.Contains("Button_");
            ti.textureType = isBtn ? TextureImporterType.Sprite : TextureImporterType.Default;
            ti.alphaIsTransparency = true; ti.mipmapEnabled = !isBtn; ti.wrapMode = TextureWrapMode.Clamp;
            ti.anisoLevel = 4; ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.SaveAndReimport();
        }
    }

    // open glass jar: lathe of a thin-walled cup, low poly
    static Mesh JarMesh(float R, float H, float t)
    {
        string p = MatDir + "/JarMesh.asset";
        var prof = new List<Vector2> {
            new Vector2(0, 0), new Vector2(R - 0.01f, 0), new Vector2(R, 0.01f), new Vector2(R, H),
            new Vector2(R + 0.004f, H + 0.004f), new Vector2(R - t, H + 0.004f), new Vector2(R - t, H),
            new Vector2(R - t, t + 0.008f), new Vector2(R - t - 0.008f, t), new Vector2(0, t) };
        var m = Lathe(prof, 28, true);
        m.name = "JarMesh";
        var oldM = AssetDatabase.LoadAssetAtPath<Mesh>(p); if (oldM) AssetDatabase.DeleteAsset(p);
        AssetDatabase.CreateAsset(m, p);
        return m;
    }

    static Mesh ConeMesh(float r, float h, int seg)
    {
        string p = MatDir + "/ArrowHeadMesh.asset";
        // tip at y=0 pointing down, base at y=h
        var m = Lathe(new List<Vector2> { new Vector2(0, 0), new Vector2(r, h), new Vector2(0, h) }, seg, true);
        m.name = "ArrowHead";
        var oldM = AssetDatabase.LoadAssetAtPath<Mesh>(p); if (oldM) AssetDatabase.DeleteAsset(p);
        AssetDatabase.CreateAsset(m, p);
        return m;
    }

    // each profile segment becomes its own ring band (hard edges between bands, smooth around)
    static Mesh Lathe(List<Vector2> prof, int seg, bool doubleSided)
    {
        var v = new List<Vector3>(); var tri = new List<int>();
        for (int s = 0; s < prof.Count - 1; s++)
        {
            int b0 = v.Count;
            for (int k = 0; k <= seg; k++)
            {
                float a = k * Mathf.PI * 2f / seg; float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                v.Add(new Vector3(prof[s].x * ca, prof[s].y, prof[s].x * sa));
                v.Add(new Vector3(prof[s + 1].x * ca, prof[s + 1].y, prof[s + 1].x * sa));
            }
            for (int k = 0; k < seg; k++)
            {
                int i0 = b0 + k * 2, i1 = i0 + 1, i2 = i0 + 2, i3 = i0 + 3;
                tri.AddRange(new[] { i0, i1, i2, i2, i1, i3 });
            }
        }
        if (doubleSided)
        {
            // back faces get their own vertices so normals don't cancel out
            int n = v.Count, tn = tri.Count;
            v.AddRange(v.ToList());
            for (int i = 0; i < tn; i += 3) tri.AddRange(new[] { tri[i] + n, tri[i + 2] + n, tri[i + 1] + n });
        }
        var m = new Mesh(); m.SetVertices(v); m.SetTriangles(tri, 0);
        m.RecalculateNormals(); m.RecalculateBounds();
        return m;
    }
}
