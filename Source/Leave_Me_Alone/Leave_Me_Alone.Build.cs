// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Leave_Me_Alone : ModuleRules
{
	public Leave_Me_Alone(ReadOnlyTargetRules Target) : base(Target)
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
			"Leave_Me_Alone",
			"Leave_Me_Alone/Variant_Platforming",
			"Leave_Me_Alone/Variant_Platforming/Animation",
			"Leave_Me_Alone/Variant_Combat",
			"Leave_Me_Alone/Variant_Combat/AI",
			"Leave_Me_Alone/Variant_Combat/Animation",
			"Leave_Me_Alone/Variant_Combat/Gameplay",
			"Leave_Me_Alone/Variant_Combat/Interfaces",
			"Leave_Me_Alone/Variant_Combat/UI",
			"Leave_Me_Alone/Variant_SideScrolling",
			"Leave_Me_Alone/Variant_SideScrolling/AI",
			"Leave_Me_Alone/Variant_SideScrolling/Gameplay",
			"Leave_Me_Alone/Variant_SideScrolling/Interfaces",
			"Leave_Me_Alone/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
