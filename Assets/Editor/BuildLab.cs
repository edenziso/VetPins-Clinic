using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class BuildLab
{
    [MenuItem("VetPins/Build WebGL")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var lab = new GameObject("VetPins").AddComponent<VetPins>();
        lab.accountsEnabled = System.IO.File.Exists("accounts.enabled");
        lab.surface = Shader.Find("Standard");
        PlayerSettings.productName = "VetPins Clinic";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.runInBackground = true;
        EditorSceneManager.SaveScene(scene, "Assets/Lab.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Lab.unity", true) };
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        var result = BuildPipeline.BuildPlayer(new[] { "Assets/Lab.unity" }, "../cloud-build",
                                               BuildTarget.WebGL, BuildOptions.None);
        if (result.summary.totalErrors > 0)
            throw new System.Exception("Build failed");
    }
}
