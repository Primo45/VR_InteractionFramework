// Builds the Scene_00 lobby crowd: converts the CharacterCustomizer materials to Built-in RP,
// generates humanoid clips (walk, sit, press, drink) by solving muscle values on the real rig,
// bakes a lobby navmesh, finds bench seats, and spawns 15 random patients with LobbyNpc.
// Menu: Tools > Claude > Crowd: ...
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

public static class ClaudeLobbyCrowdBuilder
{
    const string Root = "Assets/LobbyCrowd";
    const string AnimDir = Root + "/Anim";
    const string CtrlPath = Root + "/LobbyNPC.controller";
    const string NavPath = Root + "/LobbyNavMesh.asset";
    const string CharRoot = "Assets/CharacterCustomizer";
    const string IdlePath = CharRoot + "/Characters/Human/Animations/Idle_01_Baked.FBX";
    const string ScenePath = "Assets/_Scenes/Scene_00_Launcher.unity";
    const int CrowdSize = 15;

    static string CapDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude/Crowd: Build All (Scene 00)")]
    public static void BuildAll()
    {
        FixMaterials();
        BuildAnimations();
        BuildCrowd();
        Preview();
    }

    // ======================================================================
    // 1. Materials
    // ======================================================================
    [MenuItem("Tools/Claude/Crowd: 1 Fix character materials")]
    public static void FixMaterials()
    {
        var std = Shader.Find("Standard");
        var apparel = Shader.Find("Claude/CC_Apparel");
        var hair = Shader.Find("Claude/CC_Hair");
        var invisible = Shader.Find("Claude/Invisible");
        var skin = Shader.Find("Claude/CC_Skin");
        if (apparel == null || hair == null || invisible == null) { Debug.LogError("[Crowd] Claude shaders missing"); return; }
        int n = 0;
        foreach (var g in AssetDatabase.FindAssets("t:Material", new[] { CharRoot }))
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;
            bool broken = mat.shader == null || !mat.shader.isSupported || mat.shader.name == "Hidden/InternalErrorShader" || mat.shader.name.StartsWith("Shader Graphs");
            bool ours = mat.shader != null && (mat.shader.name == "Standard" || mat.shader.name.StartsWith("Claude/"));
            if (!broken && !ours) continue;
            // URP keywords (e.g. _EMISSION) carried over would make Standard glow white
            mat.shaderKeywords = new string[0];
            mat.renderQueue = -1;
            var tex = ReadTextures(mat);
            var col = ReadColors(mat);
            string nm = mat.name;
            if (nm.Contains("Eye_AO") || nm.Contains("Eye_Water") || nm.Contains("ShadowCaster"))
                mat.shader = invisible;
            else if (tex.ContainsKey("_Tint_Mask"))
            {
                mat.shader = apparel;
                foreach (var k in new[] { "_Base_Color", "_Tint_Mask", "_Normal" }) if (tex.TryGetValue(k, out var t)) mat.SetTexture(k, t);
                foreach (var k in new[] { "_Tint", "_Tint_R", "_Tint_G", "_Tint_B" }) if (col.TryGetValue(k, out var c)) mat.SetColor(k, c);
                mat.SetFloat("_Glossiness", 0.2f);
            }
            else if (tex.ContainsKey("_Color_Map") && skin != null)
            {
                mat.shader = skin;
                foreach (var k in new[] { "_Color_Map", "_Normal_Map", "_UpperBody_Mask", "_LowerBody_Mask", "_Footwear_Mask" })
                    mat.SetTexture(k, tex.TryGetValue(k, out var t) ? t : null);
                mat.SetFloat("_Glossiness", 0.32f);
            }
            else if (Regex(nm, "Hair|Brow|Lash|Beard|Mustache|Afro|Bun|Braid|Ponytail|Fade|Buzz|Bob"))
            {
                mat.shader = hair;
                var t = First(tex, "_BaseMap", "_MainTex", "_BaseColorMap", "_Texture");
                if (t) mat.SetTexture("_BaseMap", t);
                mat.SetColor("_BaseColor", First(col, Color.white, "_BaseColor", "_Color"));
                if (tex.TryGetValue("_BumpMap", out var bm)) mat.SetTexture("_BumpMap", bm);
                mat.SetFloat("_Cutoff", nm.Contains("Lash") ? 0.25f : 0.35f);
            }
            else
            {
                mat.shader = std;
                var t = First(tex, "_BaseMap", "_MainTex", "_BaseColorMap", "_Base_Color", "_Texture");
                if (t) mat.SetTexture("_MainTex", t);
                mat.SetColor("_Color", First(col, Color.white, "_BaseColor", "_Color"));
                var nt = First(tex, "_BumpMap", "_Normal", "_Normal_Map");
                if (nt) { mat.SetTexture("_BumpMap", nt); mat.EnableKeyword("_NORMALMAP"); }
                mat.SetFloat("_Glossiness", nm.Contains("Eye") || nm.Contains("Teeth") ? 0.75f : 0.3f);
                mat.SetFloat("_Metallic", 0f);
            }
            if (mat.shader == std)
            {
                mat.SetColor("_EmissionColor", Color.black);
                mat.DisableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
                mat.SetFloat("_Mode", 0f);
            }
            EditorUtility.SetDirty(mat);
            n++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[Crowd] converted materials: " + n);
    }

    static bool Regex(string s, string pat) => System.Text.RegularExpressions.Regex.IsMatch(s, pat);
    static Texture First(Dictionary<string, Texture> d, params string[] keys) { foreach (var k in keys) if (d.TryGetValue(k, out var t) && t) return t; return null; }
    static Color First(Dictionary<string, Color> d, Color def, params string[] keys) { foreach (var k in keys) if (d.TryGetValue(k, out var c)) return c; return def; }

    static Dictionary<string, Texture> ReadTextures(Material m)
    {
        var d = new Dictionary<string, Texture>();
        var so = new SerializedObject(m);
        var arr = so.FindProperty("m_SavedProperties.m_TexEnvs");
        for (int i = 0; i < arr.arraySize; i++)
        {
            var e = arr.GetArrayElementAtIndex(i);
            var tex = e.FindPropertyRelative("second.m_Texture").objectReferenceValue as Texture;
            if (tex) d[e.FindPropertyRelative("first").stringValue] = tex;
        }
        return d;
    }

    static Dictionary<string, Color> ReadColors(Material m)
    {
        var d = new Dictionary<string, Color>();
        var so = new SerializedObject(m);
        var arr = so.FindProperty("m_SavedProperties.m_Colors");
        for (int i = 0; i < arr.arraySize; i++)
        {
            var e = arr.GetArrayElementAtIndex(i);
            d[e.FindPropertyRelative("first").stringValue] = e.FindPropertyRelative("second").colorValue;
        }
        return d;
    }

    // ======================================================================
    // 2. Animations
    // ======================================================================
    class Rig
    {
        public GameObject go; public Animator an; HumanPoseHandler h; public HumanPose pose;
        public Vector3 bodyPos; public Quaternion bodyRot;
        public Rig(GameObject prefab, Vector3 at)
        {
            go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.SetPositionAndRotation(at, Quaternion.identity);
            an = go.GetComponent<Animator>();
            h = new HumanPoseHandler(an.avatar, go.transform);
            h.GetHumanPose(ref pose);
        }
        public void Apply(float[] m)
        {
            pose.muscles = m; pose.bodyPosition = bodyPos; pose.bodyRotation = bodyRot;
            h.SetHumanPose(ref pose);
        }
        public Vector3 P(HumanBodyBones b) => go.transform.InverseTransformPoint(an.GetBoneTransform(b).position);
        public void Dispose() { h.Dispose(); Object.DestroyImmediate(go); }
    }

    static int M(string n)
    {
        int i = Array.IndexOf(HumanTrait.MuscleName, n);
        if (i < 0) throw new Exception("Muscle not found: " + n);
        return i;
    }

    static string PropName(int i)
    {
        string n = HumanTrait.MuscleName[i];
        foreach (var side in new[] { "Left", "Right" })
            foreach (var f in new[] { "Thumb", "Index", "Middle", "Ring", "Little" })
            {
                string pre = side + " " + f + " ";
                if (n.StartsWith(pre)) return side + "Hand." + f + "." + n.Substring(pre.Length);
            }
        return n;
    }

    static float Eval(AnimationClip c, string prop, float t, float def)
    {
        var cv = AnimationUtility.GetEditorCurve(c, EditorCurveBinding.FloatCurve("", typeof(Animator), prop));
        return cv != null ? cv.Evaluate(t) : def;
    }

    static Rig rig;
    static float[] baseM;

    static float Solve1(int idx, Func<float> f, float target, float[] m)
    {
        float best = m[idx], be = float.MaxValue;
        for (float v = -1f; v <= 1.0001f; v += 0.025f) { m[idx] = v; rig.Apply(m); float e = Mathf.Abs(f() - target); if (e < be) { be = e; best = v; } }
        float c = best;
        for (float v = c - 0.025f; v <= c + 0.025f; v += 0.0025f) { m[idx] = Mathf.Clamp(v, -1, 1); rig.Apply(m); float e = Mathf.Abs(f() - target); if (e < be) { be = e; best = m[idx]; } }
        m[idx] = best; rig.Apply(m); return be;
    }

    static float Solve2(int a, int b, Func<float> err, float[] m)
    {
        float ba = m[a], bb = m[b], be = float.MaxValue;
        for (float x = -1f; x <= 1.0001f; x += 0.05f)
            for (float y = -1f; y <= 1.0001f; y += 0.05f)
            { m[a] = x; m[b] = y; rig.Apply(m); float e = err(); if (e < be) { be = e; ba = x; bb = y; } }
        float ca = ba, cb = bb;
        for (float x = ca - 0.05f; x <= ca + 0.05f; x += 0.005f)
            for (float y = cb - 0.05f; y <= cb + 0.05f; y += 0.005f)
            { m[a] = Mathf.Clamp(x, -1, 1); m[b] = Mathf.Clamp(y, -1, 1); rig.Apply(m); float e = err(); if (e < be) { be = e; ba = m[a]; bb = m[b]; } }
        m[a] = ba; m[b] = bb; rig.Apply(m); return be;
    }

    static string S(bool left) => left ? "Left" : "Right";
    static HumanBodyBones Bn(bool left, HumanBodyBones l, HumanBodyBones r) => left ? l : r;

    static float Thigh(bool left)
    {
        var v = rig.P(Bn(left, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg)) - rig.P(Bn(left, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg));
        return Mathf.Atan2(v.z, -v.y) * Mathf.Rad2Deg;
    }
    static float Knee(bool left)
    {
        var hip = rig.P(Bn(left, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg));
        var knee = rig.P(Bn(left, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg));
        var foot = rig.P(Bn(left, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot));
        return Vector3.Angle(knee - hip, foot - knee);
    }
    static Vector3 Shoulder(bool left) => rig.P(Bn(left, HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm));
    static Vector3 Elbow(bool left) => rig.P(Bn(left, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm));
    static Vector3 Hand(bool left) => rig.P(Bn(left, HumanBodyBones.LeftHand, HumanBodyBones.RightHand));

    static void SolveLeg(bool left, float thighDeg, float kneeDeg, float[] m)
    {
        Solve1(M(S(left) + " Upper Leg Front-Back"), () => Thigh(left), thighDeg, m);
        Solve1(M(S(left) + " Lower Leg Stretch"), () => Knee(left), kneeDeg, m);
    }

    /// Points the upper arm along elbowDir, then twists/bends the forearm to put the hand at handTarget.
    static void SolveArm(bool left, Vector3 elbowDir, Vector3? handTarget, float elbowFlex, float[] m)
    {
        int du = M(S(left) + " Arm Down-Up"), fb = M(S(left) + " Arm Front-Back");
        int tw = M(S(left) + " Arm Twist In-Out"), fs = M(S(left) + " Forearm Stretch");
        var dir = elbowDir.normalized;
        Solve2(du, fb, () => Vector3.Angle(Elbow(left) - Shoulder(left), dir), m);
        if (handTarget.HasValue)
        {
            var ht = handTarget.Value;
            for (int it = 0; it < 2; it++)
            {
                Solve2(tw, fs, () => (Hand(left) - ht).magnitude, m);
                Solve2(du, fb, () => (Hand(left) - ht).magnitude + 0.002f * Vector3.Angle(Elbow(left) - Shoulder(left), dir), m);
            }
        }
        else
        {
            Solve1(fs, () => Vector3.Angle(Elbow(left) - Shoulder(left), Hand(left) - Elbow(left)), elbowFlex, m);
        }
    }

    static void Fingers(bool left, float[] m, float index, float others, float thumb)
    {
        foreach (var f in new[] { "Index", "Middle", "Ring", "Little" })
            for (int j = 1; j <= 3; j++)
                m[M($"{S(left)} {f} {j} Stretched")] = f == "Index" ? index : others;
        for (int j = 2; j <= 3; j++) m[M($"{S(left)} Thumb {j} Stretched")] = thumb;
    }

    static float[] C(float[] a) => (float[])a.Clone();

    public static float WalkSpeed = 1f;

    [MenuItem("Tools/Claude/Crowd: 2 Build animations")]
    public static void BuildAnimations()
    {
        EnsureFolder(Root); EnsureFolder(AnimDir);
        var idle = LoadIdle();
        if (idle == null) { Debug.LogError("[Crowd] idle clip not found"); return; }
        var prefab = CrowdPrefabs().FirstOrDefault();
        if (prefab == null) { Debug.LogError("[Crowd] no prefabs"); return; }

        rig = new Rig(prefab, new Vector3(0, -200, 0));
        try
        {
            baseM = new float[HumanTrait.MuscleCount];
            for (int i = 0; i < baseM.Length; i++) baseM[i] = Eval(idle, PropName(i), 0, 0);
            rig.bodyPos = new Vector3(Eval(idle, "RootT.x", 0, 0), Eval(idle, "RootT.y", 0, 1), Eval(idle, "RootT.z", 0, 0));
            rig.bodyRot = new Quaternion(Eval(idle, "RootQ.x", 0, 0), Eval(idle, "RootQ.y", 0, 0), Eval(idle, "RootQ.z", 0, 0), Eval(idle, "RootQ.w", 0, 1)).normalized;
            if (rig.bodyRot == new Quaternion(0, 0, 0, 0)) rig.bodyRot = Quaternion.identity;
            rig.Apply(C(baseM));

            var log = new System.Text.StringBuilder();
            log.AppendLine($"base thigh L {Thigh(true):F1} knee {Knee(true):F1} shoulder {Shoulder(true)} hand {Hand(true)}");

            // ---------- Walk ----------
            const float T = 1.1f;
            var stand = C(baseM);
            var legF = new Dictionary<bool, float[]>(); var legB = new Dictionary<bool, float[]>();
            var kneeS = new Dictionary<bool, float>(); var kneeB = new Dictionary<bool, float>();
            var armF = new Dictionary<bool, float[]>(); var armB = new Dictionary<bool, float[]>();
            foreach (var L in new[] { true, false })
            {
                var m = C(stand);
                Solve1(M(S(L) + " Upper Leg Front-Back"), () => Thigh(L), 22f, m); legF[L] = new[] { m[M(S(L) + " Upper Leg Front-Back")] };
                m = C(stand);
                Solve1(M(S(L) + " Upper Leg Front-Back"), () => Thigh(L), -17f, m); legB[L] = new[] { m[M(S(L) + " Upper Leg Front-Back")] };
                m = C(stand);
                Solve1(M(S(L) + " Lower Leg Stretch"), () => Knee(L), 4f, m); kneeS[L] = m[M(S(L) + " Lower Leg Stretch")];
                Solve1(M(S(L) + " Lower Leg Stretch"), () => Knee(L), 62f, m); kneeB[L] = m[M(S(L) + " Lower Leg Stretch")];
                float sx = L ? -1 : 1;
                m = C(stand);
                SolveArm(L, new Vector3(sx * 0.18f, -Mathf.Cos(16 * Mathf.Deg2Rad), Mathf.Sin(16 * Mathf.Deg2Rad)), null, 28f, m);
                armF[L] = ArmVals(L, m);
                m = C(stand);
                SolveArm(L, new Vector3(sx * 0.18f, -Mathf.Cos(-14 * Mathf.Deg2Rad), Mathf.Sin(-14 * Mathf.Deg2Rad)), null, 12f, m);
                armB[L] = ArmVals(L, m);
                log.AppendLine($"{S(L)} thighF {legF[L][0]:F3} thighB {legB[L][0]:F3} kneeS {kneeS[L]:F3} kneeB {kneeB[L]:F3}");
            }
            var walkKeys = new List<(float, float[], Vector3)>();
            int N = 32;
            float zMin = 1e9f, zMax = -1e9f;
            for (int k = 0; k <= N; k++)
            {
                float t = T * k / N, ph = 2 * Mathf.PI * k / N;
                var m = C(stand);
                foreach (var L in new[] { true, false })
                {
                    float p = L ? ph : ph + Mathf.PI;
                    float s = Mathf.Sin(p);
                    m[M(S(L) + " Upper Leg Front-Back")] = Mathf.LerpUnclamped(legB[L][0], legF[L][0], (s + 1) / 2);
                    float flex = Mathf.Pow(Mathf.Max(0, Mathf.Cos(p - 0.35f)), 1.6f);
                    m[M(S(L) + " Lower Leg Stretch")] = Mathf.Lerp(kneeS[L], kneeB[L], flex);
                    m[M(S(L) + " Foot Up-Down")] = stand[M(S(L) + " Foot Up-Down")] + 0.25f * flex;
                    float a = (1 - s) / 2; // arm swings opposite to the leg on the same side
                    SetArm(L, m, LerpArr(armB[L], armF[L], a));
                }
                m[M("Spine Twist Left-Right")] = stand[M("Spine Twist Left-Right")] + 0.05f * Mathf.Sin(ph);
                m[M("Chest Twist Left-Right")] = stand[M("Chest Twist Left-Right")] - 0.06f * Mathf.Sin(ph);
                var bob = new Vector3(0, 0.012f * Mathf.Cos(2 * ph), 0);
                walkKeys.Add((t, m, bob));
                if (k < N / 2) { rig.Apply(C(m)); float z = rig.P(HumanBodyBones.LeftFoot).z; zMin = Mathf.Min(zMin, z); zMax = Mathf.Max(zMax, z); }
            }
            WalkSpeed = Mathf.Clamp((zMax - zMin) / (T / 2f) * 0.95f, 0.5f, 1.6f);
            log.AppendLine($"walk foot travel {zMax - zMin:F3} speed {WalkSpeed:F2}");
            var walk = MakeClip("Walk", walkKeys, true);

            // ---------- Sit ----------
            var sit = C(stand);
            foreach (var L in new[] { true, false }) SolveLeg(L, 84f, 86f, sit);
            foreach (var L in new[] { true, false })
            {
                float sx = L ? -1 : 1;
                var knee = rig.P(Bn(L, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg));
                var hip = rig.P(Bn(L, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg));
                var ht = Vector3.Lerp(hip, knee, 0.62f) + new Vector3(sx * 0.02f, 0.1f, 0);
                SolveArm(L, new Vector3(sx * 0.2f, -0.8f, 0.5f), ht, 0, sit);
                Fingers(L, sit, 0.3f, 0.2f, 0.2f);
            }
            var sit2 = C(sit);
            sit2[M("Spine Front-Back")] += 0.04f; sit2[M("Head Nod Down-Up")] -= 0.06f; sit2[M("Head Turn Left-Right")] += 0.08f;
            var sit3 = C(sit);
            sit3[M("Head Turn Left-Right")] -= 0.1f;
            var sitClip = MakeClip("Sit", new List<(float, float[], Vector3)> { (0, sit, Vector3.zero), (2.5f, sit2, Vector3.zero), (5f, sit3, Vector3.zero), (7f, sit, Vector3.zero) }, true);
            rig.Apply(C(sit));
            log.AppendLine($"sit thigh {Thigh(true):F1} knee {Knee(true):F1} hipsY {rig.P(HumanBodyBones.Hips).y:F3} footY {rig.P(HumanBodyBones.LeftFoot).y:F3}");

            // ---------- Drink (standing and seated) ----------
            var holdS = C(stand);
            ArmHold(holdS);
            var mouthS = C(stand); ArmMouth(mouthS);
            var sipS = C(mouthS); sipS[M("Head Nod Down-Up")] += 0.25f; sipS[M("Neck Nod Down-Up")] += 0.15f;
            var drink = MakeClip("Drink", new List<(float, float[], Vector3)> {
                (0, holdS, Vector3.zero), (0.8f, mouthS, Vector3.zero), (1.1f, sipS, Vector3.zero), (2.2f, sipS, Vector3.zero),
                (2.5f, mouthS, Vector3.zero), (3.3f, holdS, Vector3.zero), (4f, holdS, Vector3.zero) }, true);

            var holdD = C(sit); ArmHold(holdD);
            var mouthD = C(sit); ArmMouth(mouthD);
            var sipD = C(mouthD); sipD[M("Head Nod Down-Up")] += 0.25f; sipD[M("Neck Nod Down-Up")] += 0.15f;
            var sitDrink = MakeClip("SitDrink", new List<(float, float[], Vector3)> {
                (0, holdD, Vector3.zero), (1.0f, mouthD, Vector3.zero), (1.3f, sipD, Vector3.zero), (2.6f, sipD, Vector3.zero),
                (3.0f, mouthD, Vector3.zero), (4.0f, holdD, Vector3.zero), (6f, holdD, Vector3.zero) }, true);

            // ---------- Press (kiosk screen / water tap) ----------
            var pressHigh = MakePress("PressHigh", stand, new Vector3(0.0f, 0.06f, 0.5f), 0f);
            var pressLow = MakePress("PressLow", stand, new Vector3(0.04f, -0.36f, 0.42f), 0.12f);

            rig.Apply(C(stand));
            File.WriteAllText(Path.Combine(CapDir, "crowd_anim_log.txt"), log.ToString());
            BuildController(idle, walk, sitClip, sitDrink, drink, pressHigh, pressLow);
            EditorPrefs.SetFloat("ClaudeCrowdWalkSpeed", WalkSpeed);
            Debug.Log("[Crowd] animations built\n" + log);
        }
        finally
        {
            rig.Dispose(); rig = null;
        }
    }

    static void ArmHold(float[] m)
    {
        var sh = Shoulder(false);
        rig.Apply(m);
        sh = Shoulder(false);
        SolveArm(false, new Vector3(0.15f, -1f, 0.08f), sh + new Vector3(0.04f, -0.3f, 0.3f), 0, m);
        Fingers(false, m, -0.35f, -0.35f, -0.2f);
    }

    static void ArmMouth(float[] m)
    {
        rig.Apply(m);
        var head = rig.P(HumanBodyBones.Head);
        var mouth = head + new Vector3(0, 0.03f, 0.11f);
        SolveArm(false, new Vector3(0.55f, -0.6f, 0.4f), mouth + new Vector3(0.03f, -0.06f, 0.07f), 0, m);
        Fingers(false, m, -0.35f, -0.35f, -0.2f);
    }

    static AnimationClip MakePress(string name, float[] stand, Vector3 reachOfs, float lean)
    {
        var rest = C(stand);
        var reach = C(stand); reach[M("Spine Front-Back")] += lean;
        rig.Apply(reach);
        var sh = Shoulder(false);
        var target = sh + reachOfs;
        SolveArm(false, (target - sh).normalized + new Vector3(0.05f, -0.15f, 0), target, 0, reach);
        Fingers(false, reach, 0.6f, -0.9f, -0.6f);
        var back = C(stand); back[M("Spine Front-Back")] += lean;
        rig.Apply(back);
        SolveArm(false, new Vector3(0.25f, -0.75f, 0.45f), target - new Vector3(0, 0, 0.13f), 0, back);
        Fingers(false, back, 0.6f, -0.9f, -0.6f);
        return MakeClip(name, new List<(float, float[], Vector3)> {
            (0, rest, Vector3.zero), (0.45f, reach, Vector3.zero), (0.75f, back, Vector3.zero), (1.05f, reach, Vector3.zero),
            (1.4f, back, Vector3.zero), (1.75f, reach, Vector3.zero), (2.1f, back, Vector3.zero), (2.6f, rest, Vector3.zero) }, true);
    }

    static readonly string[] ArmMuscles = { "Arm Down-Up", "Arm Front-Back", "Arm Twist In-Out", "Forearm Stretch" };
    static float[] ArmVals(bool L, float[] m) => ArmMuscles.Select(a => m[M(S(L) + " " + a)]).ToArray();
    static void SetArm(bool L, float[] m, float[] v) { for (int i = 0; i < ArmMuscles.Length; i++) m[M(S(L) + " " + ArmMuscles[i])] = v[i]; }
    static float[] LerpArr(float[] a, float[] b, float t) => a.Select((x, i) => Mathf.Lerp(x, b[i], t)).ToArray();

    static AnimationClip MakeClip(string name, List<(float t, float[] m, Vector3 bob)> keys, bool loop)
    {
        var clip = new AnimationClip { name = name, frameRate = 30 };
        for (int i = 0; i < HumanTrait.MuscleCount; i++)
        {
            var cv = new AnimationCurve(keys.Select(k => new Keyframe(k.t, k.m[i])).ToArray());
            for (int k = 0; k < cv.length; k++) AnimationUtility.SetKeyLeftTangentMode(cv, k, AnimationUtility.TangentMode.ClampedAuto);
            for (int k = 0; k < cv.length; k++) AnimationUtility.SetKeyRightTangentMode(cv, k, AnimationUtility.TangentMode.ClampedAuto);
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), PropName(i)), cv);
        }
        var bp = rig.bodyPos; var br = rig.bodyRot;
        Curve(clip, "RootT.x", keys.Select(k => (k.t, bp.x + k.bob.x)));
        Curve(clip, "RootT.y", keys.Select(k => (k.t, bp.y + k.bob.y)));
        Curve(clip, "RootT.z", keys.Select(k => (k.t, bp.z + k.bob.z)));
        Curve(clip, "RootQ.x", keys.Select(k => (k.t, br.x)));
        Curve(clip, "RootQ.y", keys.Select(k => (k.t, br.y)));
        Curve(clip, "RootQ.z", keys.Select(k => (k.t, br.z)));
        Curve(clip, "RootQ.w", keys.Select(k => (k.t, br.w)));
        var st = AnimationUtility.GetAnimationClipSettings(clip);
        st.loopTime = loop;
        st.loopBlendOrientation = true; st.keepOriginalOrientation = true;
        st.loopBlendPositionY = true; st.keepOriginalPositionY = true;
        st.loopBlendPositionXZ = true; st.keepOriginalPositionXZ = true;
        AnimationUtility.SetAnimationClipSettings(clip, st);
        var path = AnimDir + "/" + name + ".anim";
        var old = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (old != null) { EditorUtility.CopySerialized(clip, old); EditorUtility.SetDirty(old); return old; }
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static void Curve(AnimationClip c, string prop, IEnumerable<(float t, float v)> keys)
    {
        var cv = new AnimationCurve(keys.Select(k => new Keyframe(k.t, k.v)).ToArray());
        AnimationUtility.SetEditorCurve(c, EditorCurveBinding.FloatCurve("", typeof(Animator), prop), cv);
    }

    static AnimationClip LoadIdle()
    {
        var mi = AssetImporter.GetAtPath(IdlePath) as ModelImporter;
        if (mi != null)
        {
            var clips = mi.clipAnimations.Length > 0 ? mi.clipAnimations : mi.defaultClipAnimations;
            if (clips.Length > 0 && !clips[0].loopTime)
            {
                foreach (var c in clips) { c.loopTime = true; c.lockRootRotation = true; c.lockRootHeightY = true; c.lockRootPositionXZ = true; c.keepOriginalPositionY = true; }
                mi.clipAnimations = clips;
                mi.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAllAssetsAtPath(IdlePath).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
    }

    static void BuildController(AnimationClip idle, AnimationClip walk, AnimationClip sit, AnimationClip sitDrink, AnimationClip drink, AnimationClip pressHigh, AnimationClip pressLow)
    {
        AssetDatabase.DeleteAsset(CtrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(CtrlPath);
        ctrl.AddParameter("WalkMul", AnimatorControllerParameterType.Float);
        var ps = ctrl.parameters; ps[0].defaultFloat = 1f; ctrl.parameters = ps;
        var sm = ctrl.layers[0].stateMachine;
        var sIdle = sm.AddState("Idle", new Vector3(300, 0)); sIdle.motion = idle;
        var sWalk = sm.AddState("Walk", new Vector3(300, 60)); sWalk.motion = walk; sWalk.speedParameterActive = true; sWalk.speedParameter = "WalkMul";
        sm.AddState("Sit", new Vector3(300, 120)).motion = sit;
        sm.AddState("SitDrink", new Vector3(300, 180)).motion = sitDrink;
        sm.AddState("Drink", new Vector3(550, 0)).motion = drink;
        sm.AddState("PressHigh", new Vector3(550, 60)).motion = pressHigh;
        sm.AddState("PressLow", new Vector3(550, 120)).motion = pressLow;
        sm.defaultState = sIdle;
        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
    }

    // ======================================================================
    // 3. Crowd in Scene 00
    // ======================================================================
    static List<GameObject> CrowdPrefabs()
    {
        return AssetDatabase.FindAssets("t:Prefab", new[] { CharRoot + "/CustomPrefabs" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.EndsWith("_Prefab.prefab") && !p.Contains("Doctor"))
            .OrderBy(p => p)
            .Select(AssetDatabase.LoadAssetAtPath<GameObject>)
            .Where(g => g != null && g.GetComponent<Animator>() != null)
            .ToList();
    }

    [MenuItem("Tools/Claude/Crowd: 3 Build crowd in Scene 00")]
    public static void BuildCrowd()
    {
        if (EditorSceneManager.GetActiveScene().path != ScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath);
        }
        var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(CtrlPath);
        if (ctrl == null) { Debug.LogError("[Crowd] build animations first"); return; }
        var reception = GameObject.Find("MedicalReception");
        if (reception == null) { Debug.LogError("[Crowd] MedicalReception not found"); return; }

        var old = GameObject.Find("LobbyCrowd");
        if (old != null) Object.DestroyImmediate(old);
        var root = new GameObject("LobbyCrowd");
        var mgr = root.AddComponent<LobbyCrowdManager>();

        float floorY = -2f;
        var floor = reception.transform.Find("Architecture/Floor");
        if (floor != null) floorY = floor.position.y;

        // --- navmesh ---
        var nav = BakeNavMesh(reception.transform, floorY);
        mgr.navMesh = nav;
        NavMesh.RemoveAllNavMeshData();
        var navInst = NavMesh.AddNavMeshData(nav);

        // --- seats ---
        var seatsRoot = new GameObject("Seats").transform; seatsRoot.SetParent(root.transform, false);
        var waiting = reception.transform.Find("Waiting_Area");
        int si = 0;
        foreach (Transform b in waiting)
        {
            if (!b.name.StartsWith("Waiting_Bench")) continue;
            foreach (var (pos, fwd) in BenchSeats(b, floorY))
            {
                var s = new GameObject("Seat_" + (si++)).transform;
                s.SetParent(seatsRoot, false);
                s.SetPositionAndRotation(pos, Quaternion.LookRotation(fwd));
                mgr.seats.Add(s);
            }
        }

        // --- stations ---
        var pts = new GameObject("Points").transform; pts.SetParent(root.transform, false);
        mgr.waterStand = StationPoint(pts, "WaterStand", Find(reception, "Water_Dispenser"), 0.4f, Vector3.left);
        mgr.kioskStand = StationPoint(pts, "KioskStand", Find(reception, "Queue_Kiosk"), 0.38f, Vector3.right);
        var bin = Find(reception, "Trash_Bin_1");
        if (bin != null)
        {
            var c = new Vector3(0, floorY, 2.77f) - bin.position; c.y = 0;
            mgr.trashStand = MakePoint(pts, "TrashStand", bin.position + c.normalized * 0.45f, -c);
        }
        var wander = new (string, Vector3, Vector3)[] {
            ("Wander_TV", new Vector3(4.75f, 0, 1.6f), Vector3.right),
            ("Wander_PosterCheckup", new Vector3(5.25f, 0, 3.0f), Vector3.right),
            ("Wander_PosterHandwash", new Vector3(5.25f, 0, -1.15f), Vector3.right),
            ("Wander_ExamSign", new Vector3(5.1f, 0, 4.6f), Vector3.right),
            ("Wander_Reception_L", new Vector3(-1.4f, 0, 4.3f), Vector3.forward),
            ("Wander_Reception_R", new Vector3(1.1f, 0, 4.3f), Vector3.forward),
            ("Wander_Art", new Vector3(-4.6f, 0, 6.8f), Vector3.forward),
            ("Wander_Clock", new Vector3(4.4f, 0, 6.8f), Vector3.forward),
            ("Wander_Window", new Vector3(-5.35f, 0, 3.6f), Vector3.left),
            ("Wander_Entrance", new Vector3(1.6f, 0, -1.4f), Vector3.back),
            ("Wander_Entrance_L", new Vector3(-1.8f, 0, -1.5f), Vector3.back),
        };
        foreach (var (n, p, f) in wander)
        {
            var w = MakePoint(pts, n, new Vector3(p.x, floorY, p.z), f);
            if (w != null) mgr.wanderPoints.Add(w);
        }

        // --- people ---
        var prefabs = CrowdPrefabs();
        var rnd = new System.Random();
        var pick = prefabs.OrderBy(_ => rnd.Next()).Take(CrowdSize).ToList();
        var people = new GameObject("People").transform; people.SetParent(root.transform, false);
        float walkSpeed = EditorPrefs.GetFloat("ClaudeCrowdWalkSpeed", 1f);
        var standSpots = mgr.wanderPoints.ToList();
        for (int i = 0; i < pick.Count; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(pick[i], people);
            go.name = "NPC_" + pick[i].name.Replace("_Prefab", "");
            StripPhysics(go);
            var an = go.GetComponent<Animator>();
            an.runtimeAnimatorController = ctrl;
            an.applyRootMotion = false;
            an.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            var ag = go.AddComponent<NavMeshAgent>();
            ag.radius = 0.22f; ag.height = 1.7f; ag.baseOffset = 0f; ag.speed = 0.85f;
            ag.obstacleAvoidanceType = ObstacleAvoidanceType.MedQualityObstacleAvoidance;
            var npc = go.AddComponent<LobbyNpc>();
            npc.manager = mgr;
            npc.walkClipSpeed = walkSpeed;
            npc.startSeated = i < 9;
            var spot = standSpots.Count > 0 ? standSpots[i % standSpots.Count] : root.transform;
            var off = new Vector3((i / standSpots.Count) * 0.5f, 0, 0);
            go.transform.SetPositionAndRotation(spot.position + off, spot.rotation);
        }

        navInst.Remove();
        EditorSceneManager.MarkSceneDirty(root.scene);
        EditorSceneManager.SaveScene(root.scene);
        Debug.Log($"[Crowd] built: seats {mgr.seats.Count}, wander {mgr.wanderPoints.Count}, people {pick.Count}");
    }

    static Transform Find(GameObject root, string name) => root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);

    static void StripPhysics(GameObject go)
    {
        foreach (var c in go.GetComponentsInChildren<Joint>(true)) Object.DestroyImmediate(c);
        foreach (var c in go.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(c);
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        foreach (var c in go.GetComponentsInChildren<CC.PhysicsManager>(true)) Object.DestroyImmediate(c);
    }

    static Transform MakePoint(Transform parent, string name, Vector3 pos, Vector3 fwd)
    {
        if (NavMesh.SamplePosition(pos, out var hit, 1.2f, NavMesh.AllAreas)) pos = hit.position;
        else Debug.LogWarning("[Crowd] point off navmesh: " + name);
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        fwd.y = 0;
        t.SetPositionAndRotation(pos, Quaternion.LookRotation(fwd.sqrMagnitude > 0 ? fwd.normalized : Vector3.forward));
        return t;
    }

    /// front = the world direction the machine's screen / tap faces (the model axes are tilted by the FBX import, so it is given explicitly)
    static Transform StationPoint(Transform parent, string name, Transform machine, float gap, Vector3 front)
    {
        if (machine == null) { Debug.LogWarning("[Crowd] missing " + name); return null; }
        var b = MachineBounds(machine.gameObject);
        var fwd = front.normalized;
        float half = Mathf.Abs(Vector3.Dot(b.extents, new Vector3(Mathf.Abs(fwd.x), 0, Mathf.Abs(fwd.z))));
        var p = new Vector3(b.center.x, machine.position.y, b.center.z) + fwd * (half + gap);
        return MakePoint(parent, name, p, -fwd);
    }

    static Bounds MachineBounds(GameObject g)
    {
        var rs = g.GetComponentsInChildren<Renderer>();
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    /// Finds the three seats of a bench from its mesh: the backrest is the high vertices,
    /// the seat top is the highest vertex below ~0.62 m in front of the backrest.
    static IEnumerable<(Vector3, Vector3)> BenchSeats(Transform bench, float floorY)
    {
        var pts = new List<Vector3>();
        foreach (var mf in bench.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            var mtx = mf.transform.localToWorldMatrix;
            foreach (var v in mf.sharedMesh.vertices) pts.Add(mtx.MultiplyPoint3x4(v));
        }
        if (pts.Count == 0) yield break;
        var b = new Bounds(pts[0], Vector3.zero); foreach (var p in pts) b.Encapsulate(p);
        float h = b.size.y;
        var high = pts.Where(p => p.y > b.min.y + 0.72f * h).ToList();
        var backMean = high.Count > 0 ? new Vector3(high.Average(p => p.x), 0, high.Average(p => p.z)) : b.center;
        var fwd = new Vector3(b.center.x, 0, b.center.z) - new Vector3(backMean.x, 0, backMean.z);
        if (Mathf.Abs(fwd.x) > Mathf.Abs(fwd.z)) fwd = new Vector3(Mathf.Sign(fwd.x), 0, 0); else fwd = new Vector3(0, 0, Mathf.Sign(fwd.z));
        var right = Vector3.Cross(Vector3.up, fwd);
        var c = new Vector3(b.center.x, 0, b.center.z);
        var seatPts = pts.Where(p => p.y > floorY + 0.3f && p.y < floorY + 0.62f && Vector3.Dot(p - c, fwd) > -0.05f).ToList();
        float seatTop = seatPts.Count > 0 ? seatPts.Max(p => p.y) : floorY + 0.45f;
        var top = seatPts.Where(p => p.y > seatTop - 0.03f).ToList();
        float depth = top.Count > 0 ? top.Average(p => Vector3.Dot(p - c, fwd)) : 0f;
        float uMin = pts.Min(p => Vector3.Dot(p - c, right)), uMax = pts.Max(p => Vector3.Dot(p - c, right));
        for (int i = 0; i < 3; i++)
        {
            float u = Mathf.Lerp(uMin, uMax, (i + 0.5f) / 3f);
            var pos = c + right * u + fwd * (depth - 0.06f);
            pos.y = seatTop + 0.09f;
            yield return (pos, fwd);
        }
    }

    static NavMeshData BakeNavMesh(Transform reception, float floorY)
    {
        var sources = new List<NavMeshBuildSource>();
        NavMeshBuilder.CollectSources(reception, ~0, NavMeshCollectGeometry.RenderMeshes, 0, new List<NavMeshBuildMarkup>(), sources);
        // keep the VR player's spot (and the login canvas in front of it) free of NPCs
        sources.Add(new NavMeshBuildSource
        {
            shape = NavMeshBuildSourceShape.ModifierBox,
            transform = Matrix4x4.TRS(new Vector3(0, floorY, 0.8f), Quaternion.identity, Vector3.one),
            size = new Vector3(1.4f, 4f, 3.0f),
            area = 1
        });
        var settings = NavMesh.GetSettingsByID(0);
        settings.agentRadius = 0.22f; settings.agentHeight = 1.7f; settings.agentClimb = 0.2f; settings.agentSlope = 30f;
        var bounds = new Bounds(new Vector3(0, floorY + 1f, 2.5f), new Vector3(14f, 4f, 16f));
        var data = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
        data.name = "LobbyNavMesh";
        AssetDatabase.DeleteAsset(NavPath);
        AssetDatabase.CreateAsset(data, NavPath);
        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<NavMeshData>(NavPath);
    }

    static void EnsureFolder(string p)
    {
        if (AssetDatabase.IsValidFolder(p)) return;
        var parent = Path.GetDirectoryName(p).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(p));
    }


    // ======================================================================
    // 5. Textures: cap at 1024 so 15 characters fit in a standalone headset's memory
    // ======================================================================
    [MenuItem("Tools/Claude/Crowd: 5 Optimize character textures (1024)")]
    public static void OptimizeTextures()
    {
        int n = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { CharRoot }))
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (!(AssetImporter.GetAtPath(p) is TextureImporter ti)) continue;
                bool changed = false;
                if (ti.maxTextureSize > 1024) { ti.maxTextureSize = 1024; changed = true; }
                if (ti.textureCompression == TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Compressed; changed = true; }
                if (changed) { ti.SaveAndReimport(); n++; }
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();
        Debug.Log("[Crowd] textures capped: " + n);
    }

    // ======================================================================
    // 4. Preview captures (edit mode): poses on one character + the posed crowd
    // ======================================================================
    [MenuItem("Tools/Claude/Crowd: 4 Preview captures")]
    public static void Preview()
    {
        Directory.CreateDirectory(CapDir);
        var root = GameObject.Find("LobbyCrowd");
        var mgr = root ? root.GetComponent<LobbyCrowdManager>() : null;
        if (mgr == null) { Debug.LogError("[Crowd] build crowd first"); return; }
        var xr = GameObject.Find("XR Rig Advanced");
        var canvas = GameObject.Find("Canvas");
        bool canvasOn = canvas && canvas.activeSelf;
        if (canvas) canvas.SetActive(false);

        var clips = new Dictionary<string, AnimationClip>();
        foreach (var n in new[] { "Walk", "Sit", "SitDrink", "Drink", "PressHigh", "PressLow" })
            clips[n] = AssetDatabase.LoadAssetAtPath<AnimationClip>(AnimDir + "/" + n + ".anim");
        clips["Idle"] = AssetDatabase.LoadAllAssetsAtPath(IdlePath).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));

        var npcs = root.GetComponentsInChildren<LobbyNpc>().ToList();
        var saved = new List<(Transform, Vector3, Quaternion)>();
        foreach (var t in root.GetComponentsInChildren<Transform>()) saved.Add((t, t.localPosition, t.localRotation));
        try
        {
            // pose sheet on the first NPC
            var a = npcs[0];
            var at = new Vector3(0, -2f, 3.7f);
            var poses = new (string clip, float t)[] { ("Idle", 0.5f), ("Walk", 0.27f), ("Walk", 0.82f), ("Sit", 0f), ("PressHigh", 0.45f), ("PressLow", 0.45f), ("Drink", 1.6f), ("SitDrink", 1.8f) };
            for (int i = 0; i < poses.Length; i++)
            {
                a.transform.SetPositionAndRotation(at, Quaternion.Euler(0, 200, 0));
                SamplePose(a.gameObject, clips[poses[i].clip], poses[i].t);
                var look = at + Vector3.up * 0.95f;
                var cam = at + Quaternion.Euler(0, 200, 0) * new Vector3(0.9f, 0.1f, 2.1f) + Vector3.up * 1.05f;
                ClaudeSceneCapture.Capture(Path.Combine(CapDir, $"crowd_pose_{i}_{poses[i].clip}.png"), cam, Quaternion.LookRotation(look - cam), 45f, xr);
                var camSide = at + Quaternion.Euler(0, 200, 0) * new Vector3(2.2f, 0.1f, 0f) + Vector3.up * 1.0f;
                ClaudeSceneCapture.Capture(Path.Combine(CapDir, $"crowd_pose_{i}_{poses[i].clip}_side.png"), camSide, Quaternion.LookRotation(look - camSide), 45f, xr);
            }
            foreach (var (t, p, r) in saved) { t.localPosition = p; t.localRotation = r; }

            // posed crowd overview
            int seatIdx = 0;
            for (int i = 0; i < npcs.Count; i++)
            {
                var n = npcs[i];
                string clip; Transform seat = null;
                if (i < 7 && seatIdx < mgr.seats.Count) { seat = mgr.seats[(seatIdx++ * 5) % mgr.seats.Count]; clip = i % 3 == 0 ? "SitDrink" : "Sit"; }
                else if (i == 7 && mgr.waterStand) { n.transform.SetPositionAndRotation(mgr.waterStand.position, mgr.waterStand.rotation); clip = "PressLow"; }
                else if (i == 8 && mgr.kioskStand) { n.transform.SetPositionAndRotation(mgr.kioskStand.position, mgr.kioskStand.rotation); clip = "PressHigh"; }
                else if (i == 9) { clip = "Drink"; }
                else clip = i % 2 == 0 ? "Walk" : "Idle";
                if (seat != null)
                {
                    n.transform.SetPositionAndRotation(seat.position + seat.forward * 0.5f, seat.rotation);
                    SamplePose(n.gameObject, clips[clip], 1.8f);
                    var hips = n.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips);
                    n.transform.position += seat.position - hips.position;
                }
                else SamplePose(n.gameObject, clips[clip], 0.4f + 0.1f * i);
            }
            void Cap(string f, Vector3 pos, Vector3 look, float fov) => ClaudeSceneCapture.Capture(Path.Combine(CapDir, f), pos, Quaternion.LookRotation(look - pos), fov, xr);
            Cap("crowd_overview_front.png", new Vector3(-5.2f, 0.7f, -1.9f), new Vector3(0.5f, -2f, 3f), 70f);
            Cap("crowd_overview_back.png", new Vector3(5.3f, 0.7f, 6.4f), new Vector3(-1f, -2f, 1f), 70f);
            Cap("crowd_player_view.png", new Vector3(0, -0.35f, 0f), new Vector3(0, -0.9f, 3f), 80f);
            if (mgr.waterStand) Cap("crowd_water.png", mgr.waterStand.position + new Vector3(-1.6f, 1.4f, -1.4f), mgr.waterStand.position + new Vector3(0.3f, 0.9f, 0), 50f);
            if (mgr.kioskStand) Cap("crowd_kiosk.png", mgr.kioskStand.position + new Vector3(1.4f, 1.4f, 1.4f), mgr.kioskStand.position + new Vector3(-0.3f, 0.9f, 0), 50f);
        }
        finally
        {
            foreach (var (t, p, r) in saved) if (t) { t.localPosition = p; t.localRotation = r; }
            if (canvas) canvas.SetActive(canvasOn);
            EditorSceneManager.MarkSceneDirty(root.scene);
        }
        Debug.Log("[Crowd] previews written");
    }

    /// Poses a character from a humanoid clip at time t without entering Play mode.
    static void SamplePose(GameObject go, AnimationClip clip, float t)
    {
        var an = go.GetComponent<Animator>();
        using (var h = new HumanPoseHandler(an.avatar, go.transform))
        {
            var pose = new HumanPose();
            h.GetHumanPose(ref pose);
            t = clip.length > 0 ? t % clip.length : 0;
            var m = new float[HumanTrait.MuscleCount];
            for (int i = 0; i < m.Length; i++) m[i] = Eval(clip, PropName(i), t, 0);
            pose.muscles = m;
            pose.bodyPosition = new Vector3(Eval(clip, "RootT.x", t, 0), Eval(clip, "RootT.y", t, 1), Eval(clip, "RootT.z", t, 0));
            var q = new Quaternion(Eval(clip, "RootQ.x", t, 0), Eval(clip, "RootQ.y", t, 0), Eval(clip, "RootQ.z", t, 0), Eval(clip, "RootQ.w", t, 1));
            pose.bodyRotation = q.w == 0 && q.x == 0 && q.y == 0 && q.z == 0 ? Quaternion.identity : q.normalized;
            h.SetHumanPose(ref pose);
        }
    }
}
