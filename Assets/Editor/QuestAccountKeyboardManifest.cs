#if UNITY_ANDROID
using System.IO;
using System.Xml.Linq;
using UnityEditor.Android;

// Allows the existing TMP input fields to request the system keyboard on Quest.
internal sealed class QuestAccountKeyboardManifest : IPostGenerateGradleAndroidProject
{
    private static readonly XNamespace Android = "http://schemas.android.com/apk/res/android";
    private const string OverlayKeyboard = "oculus.software.overlay_keyboard";

    public int callbackOrder => 100;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
        var document = XDocument.Load(manifestPath);
        var manifest = document.Root;
        foreach (var feature in manifest.Elements("uses-feature"))
        {
            if ((string)feature.Attribute(Android + "name") == OverlayKeyboard)
                return;
        }

        manifest.Add(new XElement("uses-feature",
            new XAttribute(Android + "name", OverlayKeyboard),
            new XAttribute(Android + "required", "false")));
        document.Save(manifestPath);
    }
}
#endif
