#if UNITY_EDITOR
using UnityEditor;

/// <summary>Short menu paths for the long "Tools/Claude" test items (that submenu is taller than the screen).</summary>
public static class ClaudeFullTestShortcut
{
    [MenuItem("Tools/Claude Props/Full game test - all scenes")]
    static void All() => ClaudeGameTestMenu.Run();

    [MenuItem("Tools/Claude Props/Round play test - 10 cases")]
    static void Round() => ClaudeRoundPlayTest.Run();
}
#endif
