#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

internal class ToggleActiveStateShortcut
{
    [Shortcut("Hierarchy/Toggle Active State", typeof(SceneHierarchyWindow), KeyCode.Space)]
    private static void ToggleActiveState()
    {
        EditorApplication.ExecuteMenuItem("GameObject/Toggle Active State");
    }
}
#endif
