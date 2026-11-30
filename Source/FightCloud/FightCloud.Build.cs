// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class FightCloud : ModuleRules
{
	public FightCloud(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"FightCloud",
			"FightCloud/Variant_Platforming",
			"FightCloud/Variant_Platforming/Animation",
			"FightCloud/Variant_Combat",
			"FightCloud/Variant_Combat/AI",
			"FightCloud/Variant_Combat/Animation",
			"FightCloud/Variant_Combat/Gameplay",
			"FightCloud/Variant_Combat/Interfaces",
			"FightCloud/Variant_Combat/UI",
			"FightCloud/Variant_SideScrolling",
			"FightCloud/Variant_SideScrolling/AI",
			"FightCloud/Variant_SideScrolling/Gameplay",
			"FightCloud/Variant_SideScrolling/Interfaces",
			"FightCloud/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
