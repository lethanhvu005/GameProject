using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using DungeonEscape;

[InitializeOnLoad]
public static class DungeonSmokeRunner
{
    static DungeonSmokeRunner() { EditorApplication.playModeStateChanged += Changed; }
    public static void Run()
    {
        SessionState.SetBool("DungeonSmoke", true);
        EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        EditorApplication.isPlaying = true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("DungeonSmoke", false))
        {
            SessionState.SetBool("DungeonSmoke", false);
            new GameObject("Runtime validation").AddComponent<DungeonRuntimeValidation>();
        }
    }
}
