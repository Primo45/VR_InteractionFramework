// Keeps exactly one AudioListener active after every scene load: the one on the main (headset) camera.
// The SoundManager objects in several scenes also carry an AudioListener, which made Unity log
// "There are N audio listeners in the scene" every frame.
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SingleAudioListener
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        Fix();
        SceneManager.sceneLoaded += (s, m) => Fix();
    }

    static void Fix()
    {
        var listeners = Object.FindObjectsOfType<AudioListener>();
        if (listeners.Length <= 1) return;
        var cam = Camera.main;
        AudioListener keep = cam != null ? cam.GetComponent<AudioListener>() : null;
        if (keep == null)
            foreach (var l in listeners) if (l.GetComponent<Camera>() != null) { keep = l; break; }
        if (keep == null) keep = listeners[0];
        foreach (var l in listeners) if (l != keep) l.enabled = false;
        keep.enabled = true;
    }
}
