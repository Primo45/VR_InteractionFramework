using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Patient prefabs from CharCreator → this (Built-in, Android/Quest) project:
/// 1) report missing references, 2) switch URP materials to the shaders the other patients already use here,
/// 3) shrink textures/meshes for Quest, 4) add the new patients to every CasePatientSwitcher, 5) size report.
public static class ClaudePatientsImport
{
    const string Root = "Assets/CharacterCustomizer/CustomPrefabs";
    static StringBuilder log;

    [MenuItem("Tools/Claude Look/Patients: import check + Quest optimise")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        log = new StringBuilder("# Patients import + Quest optimise\n\n");
        AssetDatabase.Refresh();
        var prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { Root }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p).ToList();
        log.AppendLine($"- patient prefabs: {prefabs.Count}: " + string.Join(", ", prefabs.Select(Path.GetFileNameWithoutExtension)));

        // ---------- 1) missing references (guid not in this project)
        var rx = new Regex(@"guid: ([0-9a-f]{32})");
        var files = Directory.GetFiles(Root, "*.*", SearchOption.AllDirectories).Where(f => f.EndsWith(".prefab") || f.EndsWith(".mat")).ToList();
        var missing = new Dictionary<string, List<string>>();
        foreach (var f in files)
            foreach (Match m in rx.Matches(File.ReadAllText(f)))
            {
                var g = m.Groups[1].Value;
                if (g.StartsWith("0000000000000000")) continue;
                if (string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(g)))
                { if (!missing.TryGetValue(g, out var l)) missing[g] = l = new List<string>(); if (!l.Contains(f)) l.Add(f.Replace('\\', '/')); }
            }
        log.AppendLine($"- missing guids: {missing.Count}");
        foreach (var kv in missing) log.AppendLine($"  - {kv.Key} used by {string.Join(" | ", kv.Value.Take(3))}{(kv.Value.Count > 3 ? " …" : "")}");

        // ---------- 2) URP / broken shaders → the shader the same material uses in the other (already converted) patients
        var mats = AssetDatabase.FindAssets("t:Material", new[] { Root }).Select(g => AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g))).Where(m => m).ToList();
        bool Bad(Material m) => m.shader == null || m.shader.name == "Hidden/InternalErrorShader" || m.shader.name.StartsWith("Shader Graphs/") || m.shader.name.Contains("Universal");
        var good = mats.Where(m => !Bad(m)).GroupBy(m => m.name).ToDictionary(g => g.Key, g => g.GroupBy(x => x.shader).OrderByDescending(x => x.Count()).First().Key);
        var fallbackApparel = mats.Where(m => !Bad(m) && (m.name.Contains("Shirt") || m.name.Contains("Pants") || m.name.Contains("Jeans"))).Select(m => m.shader).GroupBy(s => s).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
        int fixedMats = 0;
        foreach (var m in mats.Where(Bad))
        {
            Shader s = null;
            if (good.TryGetValue(m.name, out var gs)) s = gs;
            else if (m.name.Contains("Hair") && good.Keys.FirstOrDefault(k => k.Contains("Hair")) is string hk) s = good[hk];
            else s = fallbackApparel ?? Shader.Find("Standard");
            var q = m.renderQueue; m.shader = s; if (q >= 2450) m.renderQueue = q;
            EditorUtility.SetDirty(m); fixedMats++;
            log.AppendLine($"  - shader fixed: {AssetDatabase.GetAssetPath(m)} -> {s.name}");
        }
        log.AppendLine($"- materials converted: {fixedMats}");
        // texture slots that point at textures this project does not have → take them from the same material of another patient
        var byName = mats.GroupBy(m => m.name).ToDictionary(g => g.Key, g => g.ToList());
        int filled = 0;
        foreach (var m in mats.Where(x => AssetDatabase.GetAssetPath(x).Contains("/DL10/")))     // only the newly imported patient
        {
            var so = new SerializedObject(m);
            var envs = so.FindProperty("m_SavedProperties.m_TexEnvs");
            bool ch = false;
            for (int i = 0; i < envs.arraySize; i++)
            {
                var e = envs.GetArrayElementAtIndex(i);
                var tex = e.FindPropertyRelative("second.m_Texture");
                if (tex.objectReferenceValue != null || tex.objectReferenceInstanceIDValue == 0) continue;   // fine, or intentionally empty
                string prop = e.FindPropertyRelative("first").stringValue;
                var donor = byName[m.name].Where(o => o != m && o.HasProperty(prop) && o.GetTexture(prop) != null).Select(o => o.GetTexture(prop)).FirstOrDefault();
                tex.objectReferenceValue = donor;                        // null clears a broken reference
                ch = true; filled++;
                log.AppendLine($"  - {AssetDatabase.GetAssetPath(m)}: {prop} -> {(donor ? donor.name : "(none)")}");
            }
            if (ch) { so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(m); }
        }
        log.AppendLine($"- broken texture slots repaired: {filled}");
        AssetDatabase.SaveAssets();

        // ---------- 3) Quest optimisation of everything the patients use
        var deps = AssetDatabase.GetDependencies(prefabs.ToArray(), true);
        long before = 0, after = 0; int nTex = 0, nModel = 0;
        foreach (var d in deps)
        {
            var imp = AssetImporter.GetAtPath(d);
            if (imp is TextureImporter ti)
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(d); if (!tex) continue;
                var cur = ti.GetPlatformTextureSettings("Android");
                int curMax = cur.overridden ? cur.maxTextureSize : ti.maxTextureSize;
                before += Est(tex, curMax, 3.56f);
                string n = Path.GetFileNameWithoutExtension(d).ToLowerInvariant();
                int max = n.Contains("head") || n.Contains("body") || n.Contains("skin") ? 1024 : (n.Contains("eye") || n.Contains("teeth") || n.Contains("lash") ? 256 : 512);
                if (n.StartsWith("t_flat") || n.Contains("transparent") || n.Contains("t_red")) max = 32;
                var a = new TextureImporterPlatformSettings
                {
                    name = "Android", overridden = true, maxTextureSize = Mathf.Min(max, Mathf.Max(32, curMax)),
                    format = TextureImporterFormat.ASTC_6x6, compressionQuality = 50, resizeAlgorithm = TextureResizeAlgorithm.Mitchell
                };
                bool same = cur.overridden && cur.maxTextureSize == a.maxTextureSize && cur.format == a.format && ti.mipmapEnabled;
                if (!same)
                {
                    ti.SetPlatformTextureSettings(a);
                    ti.mipmapEnabled = true;
                    ti.SaveAndReimport();
                }
                after += Est(tex, a.maxTextureSize, 3.56f);
                nTex++;
            }
            else if (imp is ModelImporter mi)
            {
                bool ch = false;
                if (mi.meshCompression != ModelImporterMeshCompression.Medium) { mi.meshCompression = ModelImporterMeshCompression.Medium; ch = true; }
                if (!mi.optimizeMeshPolygons || !mi.optimizeMeshVertices) { mi.optimizeMeshPolygons = true; mi.optimizeMeshVertices = true; ch = true; }
                if (mi.importCameras || mi.importLights) { mi.importCameras = false; mi.importLights = false; ch = true; }
                if (ch) { mi.SaveAndReimport(); nModel++; }
            }
        }
        log.AppendLine($"- textures set for Quest: {nTex} (ASTC 6x6; skin 1024, clothes/hair 512, eyes 256)");
        log.AppendLine($"- est. texture memory on Quest: {before / 1048576f:F0} MB -> {after / 1048576f:F0} MB");
        log.AppendLine($"- models compressed (mesh compression Medium): {nModel}");

        // triangles per patient
        foreach (var p in prefabs)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
            int tris = 0, verts = 0, bones = 0;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                Mesh m = r is SkinnedMeshRenderer s ? s.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
                if (!m || !r.enabled || !r.gameObject.activeSelf) continue;
                tris += m.triangles.Length / 3; verts += m.vertexCount;
                if (r is SkinnedMeshRenderer s2) bones = Mathf.Max(bones, s2.bones.Length);
            }
            log.AppendLine($"  - {Path.GetFileNameWithoutExtension(p)}: {tris:N0} tris, {verts:N0} verts, {bones} bones");
        }

        // ---------- 4) add patients that are missing from the CasePatientSwitchers of the build scenes
        var active = EditorSceneManager.GetActiveScene().path;
        foreach (var sc in EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path))
        {
            var scene = EditorSceneManager.OpenScene(sc, OpenSceneMode.Single);
            var sws = Object.FindObjectsByType<CasePatientSwitcher>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            bool dirty = false;
            foreach (var sw in sws)
            {
                foreach (var p in prefabs)
                {
                    string code = Path.GetFileNameWithoutExtension(p).Replace("_Prefab", "").Replace(" ", "");
                    if (code == "Doctor") continue;
                    if (sw.patients.Any(e => e != null && e.patient && (e.caseCodes ?? "").Replace(" ", "").Split(',').Contains(code))) continue;
                    // copy the placement of a patient of the same group (e.g. DL09 for DL10)
                    string grp = Regex.Match(code, "^[A-Z]+").Value;
                    var tmpl = sw.patients.Where(e => e != null && e.patient && (e.caseCodes ?? "").StartsWith(grp)).OrderByDescending(e => e.caseCodes).FirstOrDefault()
                               ?? sw.patients.FirstOrDefault(e => e != null && e.patient);
                    if (tmpl == null) continue;
                    var inst = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(p), tmpl.patient.transform.parent);
                    inst.transform.SetPositionAndRotation(tmpl.patient.transform.position, tmpl.patient.transform.rotation);
                    inst.transform.localScale = tmpl.patient.transform.localScale;
                    foreach (var c in tmpl.patient.GetComponents<Component>())
                        if (c is Animator an && inst.GetComponent<Animator>() is Animator ian) { ian.runtimeAnimatorController = an.runtimeAnimatorController; ian.applyRootMotion = an.applyRootMotion; }
                    inst.SetActive(false);
                    sw.patients.Add(new CasePatientSwitcher.Entry { caseCodes = code, patient = inst });
                    EditorUtility.SetDirty(sw); dirty = true;
                    log.AppendLine($"- {Path.GetFileNameWithoutExtension(sc)}: added {code} to {sw.name} (placed like {tmpl.caseCodes})");
                }
            }
            if (dirty) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
        }
        if (!string.IsNullOrEmpty(active)) EditorSceneManager.OpenScene(active, OpenSceneMode.Single);

        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/patients_import.md", log.ToString());
        Debug.Log("[Patients] done\n" + log);
    }

    static long Est(Texture2D t, int max, float bpp)
    {
        int w = t.width, h = t.height;
        // the imported size can already be below max; use source dimensions capped by max
        var path = AssetDatabase.GetAssetPath(t);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null) { ti.GetSourceTextureWidthAndHeight(out var sw, out var sh); w = sw; h = sh; }
        float s = Mathf.Min(1f, max / (float)Mathf.Max(w, h));
        return (long)(w * s * h * s * bpp / 8f * 1.33f);
    }
}
