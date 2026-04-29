#if UNITY_IOS
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;
using AppleAuth.Editor;

public class AppleSignInPostBuild
{
    [PostProcessBuild(100)]
    public static void OnPostProcessBuild(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;

        string projectPath = PBXProject.GetPBXProjectPath(path);
        var project = new PBXProject();
        project.ReadFromFile(projectPath);

        string mainTarget = project.GetUnityMainTargetGuid();
        string entitlementsFileName = "Unity-iPhone.entitlements";
        string entitlementsPath = Path.Combine(path, entitlementsFileName);

        var manager = new ProjectCapabilityManager(
            projectPath,
            entitlementsFileName,
            targetGuid: mainTarget
        );

        manager.AddSignInWithAppleWithCompatibility();
        manager.WriteToFile();

        // entitlements 파일이 생성됐으면 프로젝트에 추가
        if (File.Exists(entitlementsPath))
        {
            project.ReadFromFile(projectPath);
            project.AddFile(entitlementsFileName, entitlementsFileName);
            project.SetBuildProperty(mainTarget, "CODE_SIGN_ENTITLEMENTS", entitlementsFileName);
            project.WriteToFile(projectPath);
        }

        UnityEngine.Debug.Log("[AppleSignIn] Sign In with Apple capability added to Xcode project.");
    }
}
#endif
