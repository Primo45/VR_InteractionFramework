// Gives every CharCreator character (patients, doctor, lobby crowd) eyes with a dark iris and a black pupil.
// The iris centre / radius are measured on each eye mesh (the vertex looking straight ahead = iris centre,
// the ring of vertices ~30° off that axis = iris edge), then the eye material is switched to Claude/CC_Eye.
// Wet / occlusion layers that render as opaque white are made invisible.
// Menu: Tools > Claude Look > Characters: fix eyes (black pupils)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeEyeFix
{
    static readonly string[] Roots = { "Assets/CharacterCustomizer", "Assets/Resources/Patients", "Assets/LobbyCrowd" };
    static readonly string[] Layer = { "water", "occlusion", "tear", "cornea", "wet", "shadow", "_ao", "ao_" };
    static readonly string[] NotEye = { "lash", "brow", "make", "shadow", "socket" };
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static readonly StringBuilder log = new StringBuilder();

    class Measure { public Vector2 c1, c2; public float rU, rV; public int n; public string from; }

    [MenuItem("Tools/Claude Look/Characters: fix eyes (black pupils)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# Eye fix\n");
        Directory.CreateDirectory(OutDir);
        var eyeShader = Shader.Find("Claude/CC_Eye");
        var invisible = Shader.Find("Claude/Invisible");
        log.AppendLine($"- shaders: CC_Eye {(bool)eyeShader}, Invisible {(bool)invisible}\n");
        if (!eyeShader) { Write(); return; }

        var prefabs = AssetDatabase.FindAssets("t:Prefab", Roots.Where(AssetDatabase.IsValidFolder).ToArray())
            .Select(AssetDatabase.GUIDToAssetPath).Distinct().ToList();
        var measures = new Dictionary<Material, Measure>();
        var layers = new HashSet<Material>();
        var lenses = new HashSet<Material>();
        var seen = new HashSet<string>();
        int chars = 0;
        foreach (var path in prefabs)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (src == null || src.GetComponentInChildren<SkinnedMeshRenderer>(true) == null) continue;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(src);
            inst.hideFlags = HideFlags.DontSave;
            inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            bool any = false;
            foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = mats[i]; if (m == null) continue;
                    string key = (r.name + " " + m.name).ToLowerInvariant();
                    if (key.Contains("glass") || key.Contains("lens") || key.Contains("eyewear"))
                    {
                        string gd = $"{r.name} [{i}/{mats.Length}] mat '{m.name}' shader '{m.shader.name}' queue {m.renderQueue} tex {Tex(m)}";
                        if (seen.Add(gd)) log.AppendLine($"- GLASSES {Path.GetFileNameWithoutExtension(path)}: {gd}");
                        continue;
                    }
                    if (!key.Contains("eye") && !key.Contains("cornea")) continue;
                    string desc = $"{r.name} [{i}] mat '{m.name}' shader '{m.shader.name}' tex {Tex(m)}";
                    if (seen.Add(desc)) log.AppendLine($"- {Path.GetFileNameWithoutExtension(path)}: {desc}");
                    any = true;
                    if (Layer.Any(key.Contains) && !m.name.ToLowerInvariant().Contains("lash")) { layers.Add(m); continue; }
                    if (NotEye.Any(key.Contains)) continue;
                    if (!measures.ContainsKey(m))
                    {
                        var me = MeasureEye(r, i, inst.transform);
                        if (me != null) { me.from = Path.GetFileNameWithoutExtension(path) + "/" + r.name; measures[m] = me; }
                    }
                }
            }
            if (any) chars++;
            Object.DestroyImmediate(inst);
        }
        log.AppendLine($"\n- characters with eyes: {chars}, eye materials: {measures.Count}, wet/occlusion layers: {layers.Count}\n");

        foreach (var kv in measures)
        {
            var m = kv.Key; var me = kv.Value;
            var sclera = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
            if (sclera == null && m.HasProperty("_BaseMap")) sclera = m.GetTexture("_BaseMap");
            if (sclera == null) sclera = AssetDatabase.LoadAssetAtPath<Texture>("Assets/CharacterCustomizer/Characters/Human/Materials/Eyes/T_Sclera.TGA");
            Undo.RecordObject(m, "eye");
            m.shader = eyeShader;
            m.SetTexture("_ScleraTex", sclera);
            m.SetVector("_IrisCenter", new Vector4(me.c1.x, me.c1.y, me.c2.x, me.c2.y));
            m.SetFloat("_IrisRadius", me.rU * 1.22f);
            m.SetFloat("_PupilSize", 0.40f);
            m.SetFloat("_IrisAspect", Mathf.Clamp(me.rV / Mathf.Max(me.rU, 1e-4f), 0.3f, 3f));
            float h = (Mathf.Abs(m.name.GetHashCode()) % 100) / 100f;
            m.SetColor("_IrisColor", Color.Lerp(new Color(0.30f, 0.18f, 0.09f), new Color(0.16f, 0.10f, 0.06f), h));
            EditorUtility.SetDirty(m);
            log.AppendLine($"- {AssetDatabase.GetAssetPath(m)}: centre {me.c1:F3} / {me.c2:F3}, radius u {me.rU:F3} v {me.rV:F3} ({me.n} pts, from {me.from}), sclera {(sclera ? sclera.name : "-")}");
        }
        foreach (var m in layers)
        {
            bool opaque = m.shader.name != "Claude/Invisible";
            log.AppendLine($"- layer {AssetDatabase.GetAssetPath(m)} shader '{m.shader.name}' queue {m.renderQueue} → {(opaque && invisible ? "Claude/Invisible" : "kept")}");
            if (opaque && invisible) { m.shader = invisible; EditorUtility.SetDirty(m); }
        }
        // eyelashes: opaque Standard draws black bands around the eyes → alpha cutout
        foreach (var g in AssetDatabase.FindAssets("t:Material", Roots.Where(AssetDatabase.IsValidFolder).ToArray()))
        {
            var mm = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
            if (mm == null || !mm.name.ToLowerInvariant().StartsWith("m_eyelash")) continue;
            var tex = mm.HasProperty("_MainTex") ? mm.GetTexture("_MainTex") : null;
            mm.shader = Shader.Find("Standard");
            if (tex) mm.SetTexture("_MainTex", tex);
            mm.SetFloat("_Mode", 1f); mm.SetOverrideTag("RenderType", "TransparentCutout");
            mm.SetFloat("_SrcBlend", 1f); mm.SetFloat("_DstBlend", 0f); mm.SetFloat("_ZWrite", 1f);
            mm.EnableKeyword("_ALPHATEST_ON"); mm.DisableKeyword("_ALPHABLEND_ON"); mm.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mm.SetFloat("_Cutoff", 0.45f); mm.SetFloat("_Glossiness", 0.1f);
            mm.renderQueue = 2450; mm.SetFloat("_Cull", 0f);
            EditorUtility.SetDirty(mm);
            log.AppendLine($"- eyelashes → cutout: {AssetDatabase.GetAssetPath(mm)} (tex {(tex ? tex.name : "none")})");
        }
        // glasses frames (M_Glasses*) keep the apparel shader (an earlier run turned them into glass by mistake)
        var apparel = Shader.Find("Claude/CC_Apparel");
        foreach (var g in AssetDatabase.FindAssets("t:Material", Roots.Where(AssetDatabase.IsValidFolder).ToArray()))
        {
            var mm = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
            if (mm == null || !mm.name.ToLowerInvariant().StartsWith("m_glasses") || apparel == null) continue;
            if (mm.shader == apparel) continue;
            mm.shader = apparel; mm.renderQueue = -1;
            if (mm.HasProperty("_Color")) mm.SetColor("_Color", Color.white);
            EditorUtility.SetDirty(mm);
            log.AppendLine($"- glasses frame restored: {AssetDatabase.GetAssetPath(mm)}");
        }
        // glasses lenses: the apparel is attached outside the prefab hierarchy, so go by material name
        foreach (var g in AssetDatabase.FindAssets("t:Material", Roots.Where(AssetDatabase.IsValidFolder).ToArray()))
        {
            var mp = AssetDatabase.GUIDToAssetPath(g);
            var mm = AssetDatabase.LoadAssetAtPath<Material>(mp);
            if (mm == null) continue;
            string n = mm.name.ToLowerInvariant();
            if ((n.StartsWith("m_glass") && !n.StartsWith("m_glasses")) || n.Contains("lens"))
            {
                log.AppendLine($"- lens material {mp}: shader '{mm.shader.name}' queue {mm.renderQueue} tex {Tex(mm)}");
                lenses.Add(mm);
            }
        }
        foreach (var m in lenses)
        {
            // clear lenses: the eyes behind must be visible (Standard transparency did not take on these materials)
            if (invisible == null || m.shader == invisible) continue;
            m.shader = invisible;
            EditorUtility.SetDirty(m);
            log.AppendLine($"- lens → invisible (clear): {AssetDatabase.GetAssetPath(m)}");
        }
        AssetDatabase.SaveAssets();
        Shots();
        Write();
    }

    static string Tex(Material m)
    {
        var names = m.GetTexturePropertyNames().Where(n => m.GetTexture(n) != null).Select(n => n + "=" + m.GetTexture(n).name);
        return "{" + string.Join(", ", names) + "}";
    }

    /// Iris centre(s) and radius in UV from the eye geometry (character faces +Z in the prefab).
    static Measure MeasureEye(Renderer r, int sub, Transform root)
    {
        Mesh mesh; Matrix4x4 toWorld;
        if (r is SkinnedMeshRenderer smr)
        {
            mesh = new Mesh(); smr.BakeMesh(mesh, true);
            toWorld = Matrix4x4.TRS(r.transform.position, r.transform.rotation, Vector3.one);
        }
        else
        {
            var mf = r.GetComponent<MeshFilter>(); if (!mf || !mf.sharedMesh) return null;
            mesh = mf.sharedMesh; toWorld = r.transform.localToWorldMatrix;
        }
        if (sub >= mesh.subMeshCount) return null;
        var uv = mesh.uv; var verts = mesh.vertices;
        if (uv == null || uv.Length != verts.Length) return null;
        var idx = mesh.GetTriangles(sub).Distinct().ToList();
        if (idx.Count < 12) return null;
        var pts = idx.Select(i => (p: root.InverseTransformPoint(toWorld.MultiplyPoint3x4(verts[i])), uv: uv[i])).ToList();

        // split left / right eye by x
        float midX = pts.Average(p => p.p.x);
        var eyes = new[] { pts.Where(p => p.p.x < midX).ToList(), pts.Where(p => p.p.x >= midX).ToList() };
        if (eyes.Any(e => e.Count < 6)) eyes = new[] { pts };
        var res = new Measure();
        var centres = new List<Vector2>(); var ru = new List<float>(); var rv = new List<float>();
        foreach (var e in eyes)
        {
            var b = new Bounds(e[0].p, Vector3.zero); foreach (var p in e) b.Encapsulate(p.p);
            Vector3 c = b.center;
            var front = e.OrderByDescending(p => Vector3.Dot((p.p - c).normalized, Vector3.forward)).First();
            centres.Add(front.uv);
            var ring = e.Where(p => { float a = Vector3.Angle(p.p - c, Vector3.forward); return a > 24f && a < 36f; }).ToList();
            if (ring.Count < 4) ring = e.Where(p => { float a = Vector3.Angle(p.p - c, Vector3.forward); return a > 15f && a < 45f; }).ToList();
            if (ring.Count > 0)
            {
                ru.Add(Mathf.Sqrt(2f * ring.Average(p => (p.uv.x - front.uv.x) * (p.uv.x - front.uv.x))));
                rv.Add(Mathf.Sqrt(2f * ring.Average(p => (p.uv.y - front.uv.y) * (p.uv.y - front.uv.y))));
            }
            res.n += e.Count;
        }
        res.c1 = centres[0]; res.c2 = centres.Count > 1 ? centres[1] : centres[0];
        res.rU = ru.Count > 0 ? Mathf.Clamp(ru.Average(), 0.01f, 0.4f) : 0.12f;
        res.rV = rv.Count > 0 ? Mathf.Clamp(rv.Average(), 0.01f, 0.4f) : res.rU;
        return res;
    }

    // close-ups of a few patients in the exam room
    static void Shots()
    {
        EditorSceneManager.OpenScene("Assets/_Scenes/Scene_04_PhysicalExam.unity", OpenSceneMode.Single);
        var spawner = Object.FindFirstObjectByType<CasePatientSpawner>();
        if (!spawner) return;
        foreach (var code in new[] { "HT05", "DL10", "P01", "P10" })
        {
            var p = PatientRecordDatabase.FindByCode(code);
            var go = spawner.Show(p); if (!go) continue;
            go.hideFlags = HideFlags.DontSave;
            var an = go.GetComponent<Animator>();
            var head = an ? an.GetBoneTransform(HumanBodyBones.Head) : null;
            if (head)
            {
                Vector3 face = head.position + Vector3.up * 0.06f;
                Vector3 eye = face + go.transform.forward * 0.42f;
                ClaudeSceneCapture.Capture(Path.Combine(OutDir, $"eyes_{code}.png"), eye, Quaternion.LookRotation(face - eye), 30f, null);
            }
            spawner.Clear();
        }
    }

    static void Write() { File.WriteAllText(Path.Combine(OutDir, "eyes_fix.md"), log.ToString()); Debug.Log("[Eyes]\n" + log); }
}
