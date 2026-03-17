using UnrealBuildTool;

public class MinimalGameEditorTarget : TargetRules
{
    public MinimalGameEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;
        DefaultBuildSettings = BuildSettingsVersion.V4;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_3;
        ExtraModuleNames.Add("MinimalGame");
    }
}
