using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Exports an unsigned Xcode project. A GitHub Mac compiles it and SideStore signs it.
// Uses the project's own name, app ID and enabled build scenes. Run by Build-iPhone.ps1.
public static class IosExport
{
    public static void Build()
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-buildOutput");
        if (i < 0 || i + 1 >= args.Length) throw new BuildFailedException("Missing -buildOutput");
        string output = args[i + 1];

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0) throw new BuildFailedException("No scenes are enabled in the build settings");

        PlayerSettings.iOS.appleEnableAutomaticSigning = false;
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        Debug.Log($"IosExport: {PlayerSettings.productName}, {PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.iOS)}, scenes: {string.Join(", ", scenes)}");

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = BuildTarget.iOS,
            options = BuildOptions.None
        });
        Debug.Log($"IosExport: {report.summary.result}, errors {report.summary.totalErrors}, output {output}");
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("iOS export failed");
    }
}
