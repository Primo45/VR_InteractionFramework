// Debug info for the lobby crowd characters: skin textures and skinning/bone setup.
// Menu: Tools > Claude > Debug: Crowd character info
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudeCrowdDebug
{
    [MenuItem("Tools/Claude/Debug: Crowd character info")]
    public static void Run()
    {
        var sb = new StringBuilder();
        var npc = Object.FindObjectOfType<LobbyNpc>();
        if (npc == null) { Debug.LogError("no npc"); return; }
        var an = npc.GetComponent<Animator>();
        sb.AppendLine("NPC " + npc.name + " avatar " + (an.avatar ? an.avatar.name + " human=" + an.avatar.isHuman : "none"));
        var hand = an.GetBoneTransform(HumanBodyBones.LeftHand);
        sb.AppendLine("animator LeftHand bone: " + PathOf(hand, npc.transform));
        foreach (var smr in npc.GetComponentsInChildren<SkinnedMeshRenderer>(true).Take(40))
        {
            sb.AppendLine($"SMR {smr.name} enabled={smr.enabled} active={smr.gameObject.activeInHierarchy} root={(smr.rootBone ? smr.rootBone.name : "-")} bones={smr.bones.Length} hasHand={smr.bones.Contains(hand)} first={(smr.bones.Length > 0 && smr.bones[0] ? PathOf(smr.bones[0], npc.transform) : "-")}");
            foreach (var m in smr.sharedMaterials)
            {
                if (m == null) continue;
                sb.Append("   mat " + m.name + " shader " + m.shader.name + " :");
                var so = new SerializedObject(m);
                var arr = so.FindProperty("m_SavedProperties.m_TexEnvs");
                for (int i = 0; i < arr.arraySize; i++)
                {
                    var e = arr.GetArrayElementAtIndex(i);
                    var t = e.FindPropertyRelative("second.m_Texture").objectReferenceValue;
                    if (t && (m.name.Contains("Body") || m.name.Contains("Head"))) sb.Append(" " + e.FindPropertyRelative("first").stringValue + "=" + t.name);
                }
                sb.AppendLine();
            }
        }
        var types = npc.GetComponentsInChildren<Component>(true).Select(c => c ? c.GetType().Name : "null").GroupBy(x => x).Select(g => g.Key + " x" + g.Count());
        sb.AppendLine("components: " + string.Join(", ", types));
        foreach (var t in npc.GetComponentsInChildren<Transform>(true).Where(t => t.name.Contains("Constraint")).Take(5))
            sb.AppendLine("constraint obj " + PathOf(t, npc.transform) + " comps " + string.Join(",", t.GetComponents<Component>().Select(c => c ? c.GetType().Name : "null")));
        foreach (var g in AssetDatabase.FindAssets("T_Skin", new[] { "Assets/CharacterCustomizer" }))
            sb.AppendLine("skin tex " + AssetDatabase.GUIDToAssetPath(g));
        File.WriteAllText(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "crowd_debug.txt"), sb.ToString());
        Debug.Log("[CrowdDebug] written");
    }


    [MenuItem("Tools/Claude/Debug: Crowd play captures")]
    public static void PlayCaptures()
    {
        var dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "crowd_play");
        Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir)) File.Delete(f);
        var xr = GameObject.Find("XR Rig Advanced");
        var canvas = GameObject.Find("Canvas");
        bool on = canvas && canvas.activeSelf; if (canvas) canvas.SetActive(false);
        int i = 0;
        foreach (var n in Object.FindObjectsOfType<LobbyNpc>().OrderBy(n => n.name))
        {
            var an = n.GetComponent<Animator>();
            string st = "?";
            foreach (var s in new[] { "Idle", "Walk", "Sit", "SitDrink", "Drink", "PressHigh", "PressLow" })
                if (an.GetCurrentAnimatorStateInfo(0).IsName(s)) st = s;
            var t = n.transform;
            var look = t.position + Vector3.up * 0.9f;
            var cam = t.position + t.forward * 1.9f + t.right * 1.0f + Vector3.up * 1.2f;
            ClaudeSceneCapture.Capture(Path.Combine(dir, $"{i:00}_{n.name}_{st}.png"), cam, Quaternion.LookRotation(look - cam), 50f, xr);
            var side = t.position + t.right * 2.0f + Vector3.up * 1.0f;
            ClaudeSceneCapture.Capture(Path.Combine(dir, $"{i:00}_{n.name}_{st}_side.png"), side, Quaternion.LookRotation(look - side), 50f, xr);
            i++;
        }
        var mgr = Object.FindObjectOfType<LobbyCrowdManager>();
        if (mgr != null)
            foreach (var (nm, st) in new[] { ("zz_water", mgr.waterStand), ("zz_kiosk", mgr.kioskStand), ("zz_trash", mgr.trashStand) })
            {
                if (st == null) continue;
                var p = st.position - st.forward * 1.5f + st.right * 1.1f + Vector3.up * 1.6f;
                var l = st.position + st.forward * 0.3f + Vector3.up * 1.0f;
                ClaudeSceneCapture.Capture(Path.Combine(dir, nm + ".png"), p, Quaternion.LookRotation(l - p), 55f, xr);
            }
        ClaudeSceneCapture.Capture(Path.Combine(dir, "zz_overview.png"), new Vector3(-5.2f, 0.7f, -1.9f), Quaternion.LookRotation(new Vector3(0.5f, -2f, 3f) - new Vector3(-5.2f, 0.7f, -1.9f)), 70f, xr);
        if (canvas) canvas.SetActive(on);
        Debug.Log("[CrowdDebug] play captures " + i);
    }


    [MenuItem("Tools/Claude/Debug: Crowd top-down")]
    public static void TopDown()
    {
        var mgr = Object.FindObjectOfType<LobbyCrowdManager>();
        var xr = GameObject.Find("XR Rig Advanced");
        var tmp = new System.Collections.Generic.List<GameObject>();
        void Mark(Transform t, Color c)
        {
            if (t == null) return;
            var s = GameObject.CreatePrimitive(PrimitiveType.Sphere); s.transform.position = t.position + Vector3.up * 0.1f; s.transform.localScale = Vector3.one * 0.18f;
            var a = GameObject.CreatePrimitive(PrimitiveType.Cube); a.transform.position = t.position + t.forward * 0.25f + Vector3.up * 0.1f; a.transform.rotation = t.rotation; a.transform.localScale = new Vector3(0.05f, 0.05f, 0.4f);
            foreach (var g in new[] { s, a }) { g.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Unlit/Color")) { color = c }; tmp.Add(g); }
        }
        foreach (var s in mgr.seats) Mark(s, Color.green);
        Mark(mgr.waterStand, Color.blue); Mark(mgr.kioskStand, Color.red); Mark(mgr.trashStand, Color.black);
        foreach (var w in mgr.wanderPoints) Mark(w, Color.yellow);
        var hide = new System.Collections.Generic.List<GameObject>();
        foreach (var n in new[] { "Ceiling", "Ceiling_Fixtures" })
            foreach (var t in Object.FindObjectsOfType<Transform>()) if (t.name == n && t.gameObject.activeSelf) { t.gameObject.SetActive(false); hide.Add(t.gameObject); }
        var dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        ClaudeSceneCapture.Capture(Path.Combine(dir, "crowd_topdown.png"), new Vector3(0, 9f, 2.6f), Quaternion.Euler(90, 0, 0), 75f, xr);
        foreach (var g in hide) g.SetActive(true);
        foreach (var g in tmp) Object.DestroyImmediate(g);
        Debug.Log("[CrowdDebug] topdown");
    }


    [MenuItem("Tools/Claude/Debug: Crowd pose lineup (Play mode)")]
    public static void PoseLineup()
    {
        if (!Application.isPlaying) { Debug.LogError("Play mode only"); return; }
        var src = Object.FindObjectOfType<LobbyNpc>();
        var xr = GameObject.Find("XR Rig Advanced");
        var canvas = GameObject.Find("Canvas"); bool on = canvas && canvas.activeSelf; if (canvas) canvas.SetActive(false);
        var states = new[] { ("Walk", 0.25f), ("PressHigh", 0.2f), ("PressLow", 0.2f), ("Drink", 0.4f), ("SitDrink", 0.3f), ("Sit", 0.1f) };
        var clones = new System.Collections.Generic.List<GameObject>();
        var dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        for (int i = 0; i < states.Length; i++)
        {
            var go = Object.Instantiate(src.gameObject);
            Object.DestroyImmediate(go.GetComponent<LobbyNpc>());
            Object.DestroyImmediate(go.GetComponent<UnityEngine.AI.NavMeshAgent>());
            go.transform.SetPositionAndRotation(new Vector3(-2.5f + i * 1.0f, -2f, 3.6f), Quaternion.Euler(0, 180, 0));
            var an = go.GetComponent<Animator>();
            an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            an.Play(states[i].Item1, 0, states[i].Item2);
            an.Update(0f);
            clones.Add(go);
        }
        var p1 = new Vector3(0, -0.6f, 1.2f);
        ClaudeSceneCapture.Capture(Path.Combine(dir, "crowd_lineup_front.png"), p1, Quaternion.LookRotation(new Vector3(0, -1.1f, 3.6f) - p1), 70f, xr);
        var p2 = new Vector3(3.2f, -0.9f, 2.6f);
        ClaudeSceneCapture.Capture(Path.Combine(dir, "crowd_lineup_side.png"), p2, Quaternion.LookRotation(new Vector3(-0.5f, -1.2f, 3.6f) - p2), 60f, xr);
        foreach (var g in clones) Object.Destroy(g);
        if (canvas) canvas.SetActive(on);
        Debug.Log("[CrowdDebug] lineup");
    }


    [MenuItem("Tools/Claude/Debug: Machines 4 sides")]
    public static void MachineSides()
    {
        var xr = GameObject.Find("XR Rig Advanced");
        var dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        foreach (var name in new[] { "Queue_Kiosk", "Water_Dispenser" })
        {
            var m = Object.FindObjectsOfType<Transform>().FirstOrDefault(t => t.name == name);
            if (m == null) continue;
            var rs = m.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            var c = new Vector3(b.center.x, b.min.y, b.center.z);
            foreach (var (tag, d) in new[] { ("px", Vector3.right), ("nx", Vector3.left), ("pz", Vector3.forward), ("nz", Vector3.back) })
            {
                var p = c + d * 1.3f + Vector3.up * 1.5f;
                ClaudeSceneCapture.Capture(Path.Combine(dir, $"side_{name}_{tag}.png"), p, Quaternion.LookRotation(c + Vector3.up * 1.0f - p), 60f, xr);
            }
        }
        Debug.Log("[CrowdDebug] machine sides");
    }

    [MenuItem("Tools/Claude/Debug: Crowd pose closeups (Play mode)")]
    public static void PoseCloseups()
    {
        if (!Application.isPlaying) { Debug.LogError("Play mode only"); return; }
        LobbyCrowdPoseShooter.Run();
    }

    static string PathOf(Transform t, Transform root)
    {
        if (t == null) return "null";
        var s = t.name;
        while (t.parent != null && t.parent != root) { t = t.parent; s = t.name + "/" + s; }
        return s;
    }
}
