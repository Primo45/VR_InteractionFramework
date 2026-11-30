// Editor-only helper (Play mode): poses a copy of one crowd character in each animator state,
// lets it animate for a moment, and saves front/side pictures to SceneCaptures/.
// Started from Tools > Claude > Debug: Crowd pose closeups (Play mode).
#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

public class LobbyCrowdPoseShooter : MonoBehaviour
{
    public static void Run()
    {
        new GameObject("__PoseShooter").AddComponent<LobbyCrowdPoseShooter>();
    }

    IEnumerator Start()
    {
        var src = FindObjectOfType<LobbyNpc>();
        var canvas = GameObject.Find("Canvas"); bool on = canvas && canvas.activeSelf; if (canvas) canvas.SetActive(false);
        var dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        var go = Instantiate(src.gameObject);
        Destroy(go.GetComponent<LobbyNpc>());
        Destroy(go.GetComponent<UnityEngine.AI.NavMeshAgent>());
        var at = new Vector3(-4.0f, -2f, 4.2f);
        go.transform.SetPositionAndRotation(at, Quaternion.Euler(0, 180, 0));
        var an = go.GetComponent<Animator>();
        an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var states = new[] { ("Walk", 0.1f), ("Walk", 0.6f), ("PressHigh", 0.17f), ("PressLow", 0.17f), ("Drink", 0.35f), ("SitDrink", 0.3f), ("Sit", 0.1f) };
        for (int i = 0; i < states.Length; i++)
        {
            an.Play(states[i].Item1, 0, states[i].Item2);
            an.speed = 0f;
            yield return null; yield return null; yield return null;
            var look = at + Vector3.up * 0.95f;
            Shot(Path.Combine(dir, $"close_{i}_{states[i].Item1}.png"), at + new Vector3(0.9f, 1.1f, -1.9f), look);
            Shot(Path.Combine(dir, $"close_{i}_{states[i].Item1}_side.png"), at + new Vector3(2.1f, 1.0f, 0.1f), look);
            an.speed = 1f;
        }
        Destroy(go);
        if (canvas) canvas.SetActive(on);
        Debug.Log("[PoseShooter] done");
        Destroy(gameObject);
    }

    static void Shot(string file, Vector3 pos, Vector3 look)
    {
        var go = new GameObject("__shotcam");
        var cam = go.AddComponent<Camera>();
        cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));
        cam.fieldOfView = 50f; cam.nearClipPlane = 0.05f;
        var rt = new RenderTexture(1200, 900, 24);
        cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
        RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Destroy(rt); Destroy(tex); Destroy(go);
    }
}
#endif
