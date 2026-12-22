// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Saju : ModuleRules
{
	public Saju(ReadOnlyTargetRules Target) : base(Target)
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
			"Saju",
			"Saju/Variant_Platforming",
			"Saju/Variant_Platforming/Animation",
			"Saju/Variant_Combat",
			"Saju/Variant_Combat/AI",
			"Saju/Variant_Combat/Animation",
			"Saju/Variant_Combat/Gameplay",
			"Saju/Variant_Combat/Interfaces",
			"Saju/Variant_Combat/UI",
			"Saju/Variant_SideScrolling",
			"Saju/Variant_SideScrolling/AI",
			"Saju/Variant_SideScrolling/Gameplay",
			"Saju/Variant_SideScrolling/Interfaces",
			"Saju/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
