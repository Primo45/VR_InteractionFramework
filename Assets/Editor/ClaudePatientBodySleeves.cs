// Patients (Resources/Patients): measure every model and store it in PatientBodyInfo
//  - forearm / upper-arm skin radius (targets and instruments sit ON the skin),
//  - top of the head incl. hair above the Head bone (the stadiometer plate stops on the head),
//  - long right sleeves get a blend shape "SleeveRollR" (sleeve rolled up above the elbow) so the patient can roll
//    the sleeve up before the blood draw instead of the needle going through the cloth.
// The shirt meshes are copied (Assets/_Scenes/Scene_04_PhysicalExam/SleeveMeshes); the CharacterCustomizer originals
// (used by the lobby crowd) are not changed.
// Menu: Tools > Claude Look > Patients: body info + sleeves
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudePatientBodySleeves
{
    const string Root = "Assets/Resources/Patients";
    const string MeshDir = "Assets/_Scenes/Scene_04_PhysicalExam/SleeveMeshes";
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static readonly Dictionary<Mesh, Mesh> rolled = new Dictionary<Mesh, Mesh>();

    [MenuItem("Tools/Claude Look/Patients: body info + sleeves")]
    public static void Run()
    {
        var log = new StringBuilder("# Patients: body info + sleeves\n\n");
        rolled.Clear();
        if (!AssetDatabase.IsValidFolder(MeshDir)) AssetDatabase.CreateFolder("Assets/_Scenes/Scene_04_PhysicalExam", "SleeveMeshes");
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { Root }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var root = PrefabUtility.LoadPrefabContents(path);
            try { Measure(root, log); PrefabUtility.SaveAsPrefabAsset(root, path); }
            catch (System.Exception e) { log.AppendLine($"- {path}: FAILED {e.Message}"); }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory(OutDir);
        File.WriteAllText(System.IO.Path.Combine(OutDir, "patients_body.md"), log.ToString());
        Debug.Log(log.ToString());
    }

    static void Measure(GameObject root, StringBuilder log)
    {
        var an = root.GetComponentInChildren<Animator>(true);
        if (!an || !an.isHuman) { log.AppendLine($"- {root.name}: no humanoid animator"); return; }
        Transform B(HumanBodyBones b) => an.GetBoneTransform(b);
        var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var body = smrs.Where(r => r.name.StartsWith("CC_Body")).OrderBy(r => r.name.Contains("LOD0") ? 0 : 1).FirstOrDefault();
        var info = root.GetComponent<PatientBodyInfo>(); if (!info) info = root.AddComponent<PatientBodyInfo>();

        // ---------- arm radii from the body skin
        if (body)
        {
            var v = Baked(body);
            info.forearmRadius = Radius(v, B(HumanBodyBones.RightLowerArm).position, B(HumanBodyBones.RightHand).position, 0.08f, 0.26f, 0.042f);
            info.upperArmRadius = Radius(v, B(HumanBodyBones.LeftUpperArm).position, B(HumanBodyBones.LeftLowerArm).position, 0.35f, 0.65f, 0.05f);
        }
        // ---------- head top (head + hair)
        var head = B(HumanBodyBones.Head);
        float top = float.MinValue;
        foreach (var r in smrs.Where(r => (r.name.StartsWith("CC_Head") || r.name.StartsWith("Hair") || r.name.Contains("Hat")) && (r.name.Contains("LOD0") || !r.name.Contains("LOD"))))
            foreach (var p in Baked(r))
                if (new Vector2(p.x - head.position.x, p.z - head.position.z).magnitude < 0.13f) top = Mathf.Max(top, p.y);
        info.headTopAboveHeadBone = top > float.MinValue ? Mathf.Clamp(top - head.position.y, 0.12f, 0.4f) : 0.2f;

        // ---------- sleeves
        int sleeves = 0, moved = 0;
        foreach (var r in smrs)
        {
            if (!r.sharedMesh || r.name.StartsWith("CC_") || r.name.Contains("Hair") || r.name.Contains("Beard") || r.name == "Shadow") continue;
            var src = r.sharedMesh;
            if (src.name.EndsWith("_rollR")) { sleeves++; continue; }      // already done
            if (!rolled.TryGetValue(src, out var mesh))
            {
                mesh = MakeRolled(r, an, out int n);
                rolled[src] = mesh;
                if (mesh) moved += n;
            }
            if (mesh) { r.sharedMesh = mesh; sleeves++; }
        }
        info.hasLongSleeve = sleeves > 0;
        log.AppendLine($"- {root.name}: forearm r {info.forearmRadius * 100f:F1} cm, upper arm r {info.upperArmRadius * 100f:F1} cm, head top +{info.headTopAboveHeadBone * 100f:F1} cm, long-sleeve meshes {sleeves}{(moved > 0 ? $" (new, {moved} vertices roll)" : "")}");
    }

    static List<Vector3> Baked(SkinnedMeshRenderer r)
    {
        var m = new Mesh();
        r.BakeMesh(m);
        var list = new List<Vector3>(m.vertexCount);
        foreach (var v in m.vertices) list.Add(r.transform.TransformPoint(v));
        Object.DestroyImmediate(m);
        return list;
    }

    /// <summary>Skin radius around the bone line a→b, between fractions t0..t1 of its length (75th percentile).</summary>
    static float Radius(List<Vector3> verts, Vector3 a, Vector3 b, float t0, float t1, float fallback)
    {
        Vector3 d = b - a; float L = d.magnitude; if (L < 1e-4f) return fallback; d /= L;
        var rs = new List<float>();
        foreach (var p in verts)
        {
            float t = Vector3.Dot(p - a, d) / L;
            if (t < t0 || t > t1) continue;
            float r = (p - (a + d * t * L)).magnitude;
            if (r < 0.1f) rs.Add(r);
        }
        if (rs.Count < 6) return fallback;
        rs.Sort();
        return Mathf.Clamp(rs[Mathf.Clamp((int)(rs.Count * 0.75f), 0, rs.Count - 1)], 0.025f, 0.08f);
    }

    /// <summary>Copy of the shirt mesh with a "SleeveRollR" blend shape: right-forearm sleeve vertices move up into a
    /// rolled band 2–7 cm above the elbow (computed in bind space, so it is exact while the arm is straight).</summary>
    static Mesh MakeRolled(SkinnedMeshRenderer r, Animator an, out int count)
    {
        count = 0;
        var src = r.sharedMesh;
        var bones = r.bones; var bp = src.bindposes;
        if (bones == null || bones.Length == 0 || bp.Length != bones.Length) return null;
        var upT = an.GetBoneTransform(HumanBodyBones.RightUpperArm);
        var lowT = an.GetBoneTransform(HumanBodyBones.RightLowerArm);
        var handT = an.GetBoneTransform(HumanBodyBones.RightHand);
        if (!upT || !lowT || !handT) return null;
        // bone positions in mesh (bind) space
        Vector3 MeshPos(Transform t)
        {
            int i = System.Array.IndexOf(bones, t);
            if (i >= 0) return bp[i].inverse.MultiplyPoint3x4(Vector3.zero);
            return r.transform.InverseTransformPoint(t.position);
        }
        Vector3 S = MeshPos(upT), E = MeshPos(lowT), W = MeshPos(handT);
        Vector3 fDir = W - E; float L = fDir.magnitude; if (L < 1e-4f) return null; fDir /= L;
        Vector3 uDir = (S - E).normalized;
        var fore = new bool[bones.Length];
        for (int i = 0; i < bones.Length; i++) fore[i] = bones[i] && bones[i].IsChildOf(lowT);
        var verts = src.vertices; var bw = src.boneWeights;
        if (bw.Length != verts.Length) return null;
        var delta = new Vector3[verts.Length];
        for (int k = 0; k < verts.Length; k++)
        {
            var w = bw[k];
            float wf = (fore[w.boneIndex0] ? w.weight0 : 0) + (fore[w.boneIndex1] ? w.weight1 : 0) + (fore[w.boneIndex2] ? w.weight2 : 0) + (fore[w.boneIndex3] ? w.weight3 : 0);
            if (wf < 0.3f) continue;
            Vector3 v = verts[k];
            float t = Vector3.Dot(v - E, fDir) / L;
            if (t < -0.05f) continue;
            Vector3 axis = E + fDir * (t * L);
            Vector3 radial = v - axis;
            float tt = Mathf.Clamp01(t);
            Vector3 target = E + uDir * (L * (0.07f + 0.22f * tt)) + radial * (1.16f + 0.06f * tt);
            delta[k] = (target - v) * Mathf.Clamp01((wf - 0.3f) / 0.4f + 0.25f);
            count++;
        }
        if (count < 10) return null;                     // short sleeve / no sleeve on the forearm
        var mesh = Object.Instantiate(src);
        mesh.name = src.name + "_rollR";
        mesh.AddBlendShapeFrame(PatientBodyInfo.RollShape, 100f, delta, null, null);
        var file = $"{MeshDir}/{Safe(src.name)}_{src.vertexCount}_rollR.asset";
        var old = AssetDatabase.LoadAssetAtPath<Mesh>(file); if (old) AssetDatabase.DeleteAsset(file);
        AssetDatabase.CreateAsset(mesh, file);
        return mesh;
    }

    static string Safe(string s) => new string(s.Select(c => char.IsLetterOrDigit(c) || c == '_' ? c : '_').ToArray());
}
