using UnrealBuildTool;

public class PaperPractice : ModuleRules
{
    public PaperPractice(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(new string[]
        {
            "Core",
            "CoreUObject",
            "Engine",
            "InputCore",
            "EnhancedInput",   // Enhanced Input
            "Paper2D"          // спрайты и флипбуки
        });
    }
}
