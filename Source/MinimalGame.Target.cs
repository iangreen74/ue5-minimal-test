using UnrealBuildTool;

public class MinimalGameTarget : TargetRules
{
    public MinimalGameTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Game;
        DefaultBuildSettings = BuildSettingsVersion.V4;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_3;
        ExtraModuleNames.Add("MinimalGame");
    }
}
