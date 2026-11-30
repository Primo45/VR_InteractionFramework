// Removes the simulated patient (PatientAvatar) from Scene_06_Result and leaves "PatientSpot" with CasePatientSwitcher
// on the patient chair, where the project's own patient models go (one per case code, switched automatically).
// The PatientAvatar script and its material are moved to the OS trash.
// Menu: Tools > Claude > Result Scene 06: Remove simulated patient
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeRemoveSimPatient
{
    [MenuItem("Tools/Claude/Result Scene 06: Remove simulated patient")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_06_Result.unity", OpenSceneMode.Single);
        GameObject R(string n) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == n);

        var sim = R("ResultPatient");
        var spot = R("PatientSpot");
        if (spot == null)
        {
            spot = new GameObject("PatientSpot");
            if (sim != null) spot.transform.SetPositionAndRotation(sim.transform.position, sim.transform.rotation);
        }
        var sw = spot.GetComponent<CasePatientSwitcher>();
        if (sw == null) sw = spot.AddComponent<CasePatientSwitcher>();
        if (sim != null) Object.DestroyImmediate(sim);

        var ctrlGo = R("ResultController");
        var ctrl = ctrlGo ? ctrlGo.GetComponent<ResultCaseController>() : null;
        if (ctrl != null) { ctrl.patients = sw; EditorUtility.SetDirty(ctrl); }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = spot;

        foreach (var p in new[] { "Assets/_Scripts/Result/PatientAvatar.cs", "Assets/ResultTablet/Materials/Patient_Base.mat", "Assets/Editor/ClaudeModelPeek.cs" })
            if (AssetDatabase.LoadMainAssetAtPath(p) != null) AssetDatabase.MoveAssetToTrash(p);
        Debug.Log("[RemoveSimPatient] simulated patient removed; put your patient models under PatientSpot and list them in CasePatientSwitcher");
    }
}
