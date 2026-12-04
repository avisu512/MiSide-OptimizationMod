using BepInEx.Configuration;

namespace SliceCraft.OptimizationMod;

internal static class OptimizationConfig
{
	internal static ConfigEntry<bool> Enabled;

	internal static ConfigEntry<int> FpsLimit;

	internal static ConfigEntry<bool> VSyncEnabled;

	internal static ConfigEntry<int> ResolutionScalePercent;

	internal static ConfigEntry<int> TextureMipmapLimit;

	internal static ConfigEntry<int> ShadowMode;

	internal static ConfigEntry<int> AntiAliasing;

	internal static ConfigEntry<bool> PostProcessingEnabled;

	internal static ConfigEntry<bool> ReflectionProbesEnabled;

	internal static void Initialize(ConfigFile configFile)
	{
		Enabled = configFile.Bind<bool>("General", "Enabled", false, "Master switch. When true, the saved optimization settings are applied automatically on startup and re-checked while the game runs. When turned off, the game's own values are restored.");
		FpsLimit = configFile.Bind<int>("Performance", "FpsLimit", 60, "Frame rate limit. 0 = do not manage FPS (the game and other mods control it). Any other value caps the frame rate.");
		VSyncEnabled = configFile.Bind<bool>("Performance", "VSyncEnabled", false, "Vertical sync. Disabled by default because it adds input lag and can halve FPS on weak PCs.");
		ResolutionScalePercent = configFile.Bind<int>("Performance", "ResolutionScalePercent", 50, "Render resolution as a percentage of the resolution selected in the game (100 = native). 50 renders 4x fewer pixels.");
		TextureMipmapLimit = configFile.Bind<int>("Quality", "TextureMipmapLimit", 2, "Lower texture detail: 0 = full, 1 = half, 2 = quarter, 3 = eighth. Saves VRAM and memory bandwidth.");
		ShadowMode = configFile.Bind<int>("Quality", "ShadowMode", 0, "Shadows: 0 = disabled, 1 = hard only, 2 = hard + soft. Disabling shadows is the biggest single win on weak PCs.");
		AntiAliasing = configFile.Bind<int>("Quality", "AntiAliasing", 0, "MSAA samples: 0 (off), 2, 4 or 8.");
		PostProcessingEnabled = configFile.Bind<bool>("Quality", "PostProcessingEnabled", false, "Camera post-processing (bloom, depth of field, color grading and other full-screen effects).");
		ReflectionProbesEnabled = configFile.Bind<bool>("Quality", "ReflectionProbesEnabled", false, "Realtime reflection probes. Very expensive on weak GPUs.");
	}
}
