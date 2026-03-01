// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class AstarAlgorithm : ModuleRules
{
	public AstarAlgorithm(ReadOnlyTargetRules Target) : base(Target)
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
			"AstarAlgorithm",
			"AstarAlgorithm/Variant_Platforming",
			"AstarAlgorithm/Variant_Platforming/Animation",
			"AstarAlgorithm/Variant_Combat",
			"AstarAlgorithm/Variant_Combat/AI",
			"AstarAlgorithm/Variant_Combat/Animation",
			"AstarAlgorithm/Variant_Combat/Gameplay",
			"AstarAlgorithm/Variant_Combat/Interfaces",
			"AstarAlgorithm/Variant_Combat/UI",
			"AstarAlgorithm/Variant_SideScrolling",
			"AstarAlgorithm/Variant_SideScrolling/AI",
			"AstarAlgorithm/Variant_SideScrolling/Gameplay",
			"AstarAlgorithm/Variant_SideScrolling/Interfaces",
			"AstarAlgorithm/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
