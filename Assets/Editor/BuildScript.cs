using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

// GameCI calls BuildScript.BuildAndroid. The menu items are for building on a
// desktop machine with Unity installed.
public static class BuildScript
{
    const string SceneFolder = "Assets/Scenes";
    const string ScenePath = SceneFolder + "/Main.unity";
    const string OutputFolder = "build/Android";
    const string OutputFile = OutputFolder + "/AlBorg.apk";

    [MenuItem("Tools/AlBorg/Build Android APK")]
    public static void BuildAndroidMenu()
    {
        BuildAndroid();
        EditorUtility.RevealInFinder(OutputFile);
    }

    [MenuItem("Tools/AlBorg/Create Main Scene")]
    public static void CreateSceneMenu()
    {
        EnsureScene();
        Debug.Log("[AlBorg] scene ready at " + ScenePath);
    }

    public static void BuildAndroid()
    {
        EnsureScene();
        ApplyPlayerSettings();

        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogWarning("[AlBorg] could not switch the active build target to Android. Is the Android module installed?");
        }

        Directory.CreateDirectory(OutputFolder);

        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = new string[] { ScenePath };
        options.locationPathName = OutputFile;
        options.target = BuildTarget.Android;
        options.targetGroup = BuildTargetGroup.Android;
        options.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log("[AlBorg] build " + summary.result + " / bytes " + summary.totalSize + " / errors " + summary.totalErrors);

        if (summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception("[AlBorg] Android build failed: " + summary.result);
        }
    }

    static void ApplyPlayerSettings()
    {
        PlayerSettings.companyName = "Mujtaba";
        PlayerSettings.productName = "AlBorg";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.mujtaba.alborg");
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.forceInternetPermission = false;
        EditorUserBuildSettings.buildAppBundle = false;
    }

    static void EnsureScene()
    {
        if (!Directory.Exists(SceneFolder)) Directory.CreateDirectory(SceneFolder);
        if (!File.Exists(ScenePath))
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("[AlBorg] created " + ScenePath);
        }
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }
}
