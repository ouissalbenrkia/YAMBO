using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class BuildScript
{
    public static void BuildFromCommandLine()
    {
        string target = GetArg("-buildTarget") ?? "StandaloneLinux64";
        string output = GetArg("-buildOutput") ?? "Build/Menu_Yambo";

        BuildTarget buildTarget = target switch
        {
            "StandaloneLinux64"   => BuildTarget.StandaloneLinux64,
            "StandaloneWindows64" => BuildTarget.StandaloneWindows64,
            "WebGL"               => BuildTarget.WebGL,
            "Android"             => BuildTarget.Android,
            _                     => BuildTarget.StandaloneLinux64
        };

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        Directory.CreateDirectory(Path.GetDirectoryName(output)!);

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes       = scenes,
            locationPathName = output,
            target       = buildTarget,
            options      = BuildOptions.None
        });

        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log($"Build succeeded: {output}");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError($"Build failed: {report.summary.totalErrors} error(s)");
            EditorApplication.Exit(1);
        }
    }

    static string GetArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == name) return args[i + 1];
        return null;
    }
}
