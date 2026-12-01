#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public static class MobileBuildSetup
{
    private const string caminhoCena = "Assets/Scenes/Main.unity";
    private const string idPacote = "com.manus.snakeratrun";

    static MobileBuildSetup()
    {
        EditorApplication.delayCall += ConfigurarAutomaticamente;
    }

    private static void ConfigurarAutomaticamente()
    {
        if (SessionState.GetBool("HungerSnakes.MobileConfigured", false)) return;
        Configurar();
        SessionState.SetBool("HungerSnakes.MobileConfigured", true);
    }

    [MenuItem("Hunger Snakes/Configurar Build Mobile")]
    public static void Configurar()
    {
        PlayerSettings.companyName = "Manus Games";
        PlayerSettings.productName = "Hunger Snakes";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;
        PlayerSettings.defaultScreenWidth = 1080;
        PlayerSettings.defaultScreenHeight = 1920;

        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, idPacote);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, idPacote);
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(caminhoCena, true)
        };

        AssetDatabase.SaveAssets();
    }

    [MenuItem("Hunger Snakes/Gerar APK Android")]
    public static void GerarAPKAndroid()
    {
        Configurar();
        Directory.CreateDirectory("Builds/Android");
        BuildPlayerOptions opcoes = new BuildPlayerOptions
        {
            scenes = new[] { caminhoCena },
            locationPathName = "Builds/Android/Hunger Snakes.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        BuildReport relatorio = BuildPipeline.BuildPlayer(opcoes);
        if (relatorio.summary.result == BuildResult.Succeeded)
            Debug.Log("APK gerado em Builds/Android/Hunger Snakes.apk");
        else
            Debug.LogError("Falha no build Android: " + relatorio.summary.result);
    }
}
#endif
