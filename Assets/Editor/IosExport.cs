using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Exports an unsigned Xcode project. A GitHub Mac compiles it and Sideloadly signs it.
public static class IosExport
{
    public static void Build()
    {
        string output = "E:/Development/Builds/UnityTest/ios-xcode";
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-buildOutput");
        if (i >= 0 && i + 1 < args.Length) output = args[i + 1];

        PlayerSettings.productName = "UnityTest";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.example.unitytest");
        PlayerSettings.iOS.appleEnableAutomaticSigning = false;
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = output,
            target = BuildTarget.iOS,
            options = BuildOptions.None
        });
        Debug.Log($"IosExport: {report.summary.result}, errors {report.summary.totalErrors}, output {output}");
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("iOS export failed");
    }
}
