using System;
using MenuLib.API;
using MenuLib.API.Events;
using MenuLib.API.Factories;
using MenuLib.ModSettings;

namespace SliceCraft.OptimizationMod;

internal static class OptimizationMenu
{
	private static MenuOption _enabledOption;

	private static MenuOption _fpsLimitOption;

	private static MenuOption _vSyncOption;

	private static MenuOption _resolutionScaleOption;

	private static MenuOption _textureQualityOption;

	private static MenuOption _shadowsOption;

	private static MenuOption _antiAliasingOption;

	private static MenuOption _postProcessingOption;

	private static MenuOption _reflectionProbesOption;

	private static readonly int[] FpsLimitValues = new int[8] { 0, 30, 45, 60, 75, 90, 120, 144 };

	private static readonly int[] ResolutionScaleValues = new int[6] { 25, 33, 50, 66, 75, 100 };

	private static readonly int[] TextureQualityValues = new int[4] { 3, 2, 1, 0 };

	private static readonly string[] TextureQualityLabels = new string[4] { "EIGHTH", "QUARTER", "HALF", "FULL" };

	private static readonly int[] AntiAliasingValues = new int[4] { 0, 2, 4, 8 };

	internal static void RegisterMenuBuilder()
	{
		InitializedEvent.AddEventListener(Build);
	}

	private static void Build()
	{
		GameMenu modMenu = SettingsManager.GetModMenu("OPTIMIZATION");
		_enabledOption = AddToggle(modMenu, EnabledLabel(), ToggleEnabled);
		GameMenu nextLocation = CreatePresetsMenu(modMenu);
		new MenuOptionFactory().SetName("PRESETS").SetParent(modMenu).PlaceOptionBefore(modMenu.MenuOptions.Count - 1)
			.SetNextLocation(nextLocation)
			.Build();
		GameMenu nextLocation2 = CreateGraphicsMenu(modMenu);
		new MenuOptionFactory().SetName("GRAPHICS").SetParent(modMenu).PlaceOptionBefore(modMenu.MenuOptions.Count - 1)
			.SetNextLocation(nextLocation2)
			.Build();
		new MenuOptionFactory().SetParent(modMenu).PlaceOptionBefore(modMenu.MenuOptions.Count - 1).BuildMenuDivider();
		new MenuOptionFactory().SetName("Makes the game run better on a weak PC.").SetParent(modMenu).PlaceOptionBefore(modMenu.MenuOptions.Count - 1)
			.SetNextLocation(modMenu)
			.Build();
	}

	private static GameMenu CreatePresetsMenu(GameMenu parentMenu)
	{
		GameMenu gameMenu = new MenuFactory().SetTitle("OPTIMIZATION PRESETS").SetBackButton(parentMenu).Build();
		AddAction(gameMenu, "APPLY LOW PRESET (WEAK PC)", delegate
		{
			OptimizationSettings.ApplyPreset(Preset.Low);
			RefreshLabels();
		});
		AddAction(gameMenu, "APPLY MEDIUM PRESET", delegate
		{
			OptimizationSettings.ApplyPreset(Preset.Medium);
			RefreshLabels();
		});
		AddAction(gameMenu, "APPLY HIGH PRESET", delegate
		{
			OptimizationSettings.ApplyPreset(Preset.High);
			RefreshLabels();
		});
		AddAction(gameMenu, "RESTORE GAME DEFAULTS", delegate
		{
			OptimizationSettings.ApplyPreset(Preset.Default);
			RefreshLabels();
		});
		new MenuOptionFactory().SetParent(gameMenu).PlaceOptionBefore(gameMenu.MenuOptions.Count - 1).BuildMenuDivider();
		new MenuOptionFactory().SetName("Presets apply instantly and are saved.").SetParent(gameMenu).PlaceOptionBefore(gameMenu.MenuOptions.Count - 1)
			.SetNextLocation(gameMenu)
			.Build();
		return gameMenu;
	}

	private static GameMenu CreateGraphicsMenu(GameMenu parentMenu)
	{
		GameMenu gameMenu = new MenuFactory().SetTitle("OPTIMIZATION GRAPHICS").SetBackButton(parentMenu).Build();
		_fpsLimitOption = AddToggle(gameMenu, FpsLimitLabel(), CycleFpsLimit);
		_vSyncOption = AddToggle(gameMenu, VSyncLabel(), ToggleVSync);
		_resolutionScaleOption = AddToggle(gameMenu, ResolutionScaleLabel(), CycleResolutionScale);
		_textureQualityOption = AddToggle(gameMenu, TextureQualityLabel(), CycleTextureQuality);
		_shadowsOption = AddToggle(gameMenu, ShadowsLabel(), CycleShadows);
		_antiAliasingOption = AddToggle(gameMenu, AntiAliasingLabel(), CycleAntiAliasing);
		_postProcessingOption = AddToggle(gameMenu, PostProcessingLabel(), TogglePostProcessing);
		_reflectionProbesOption = AddToggle(gameMenu, ReflectionProbesLabel(), ToggleReflectionProbes);
		new MenuOptionFactory().SetParent(gameMenu).PlaceOptionBefore(gameMenu.MenuOptions.Count - 1).BuildMenuDivider();
		new MenuOptionFactory().SetName("Changes apply while OPTIMIZATION is ON.").SetParent(gameMenu).PlaceOptionBefore(gameMenu.MenuOptions.Count - 1)
			.SetNextLocation(gameMenu)
			.Build();
		return gameMenu;
	}

	// Inserts a clickable row above the BACK button, like the rest of the mod menus do.
	private static MenuOption AddToggle(GameMenu menu, string label, Action onClick)
	{
		return new MenuOptionFactory().SetName(label).SetParent(menu).PlaceOptionBefore(menu.MenuOptions.Count - 1)
			.SetNextLocation(menu)
			.SetOnClick(onClick)
			.Build();
	}

	private static void AddAction(GameMenu menu, string label, Action onClick)
	{
		new MenuOptionFactory().SetName(label).SetParent(menu).PlaceOptionBefore(menu.MenuOptions.Count - 1)
			.SetNextLocation(menu)
			.SetOnClick(onClick)
			.Build();
	}

	private static void ToggleEnabled()
	{
		if (OptimizationSettings.IsEnabled)
		{
			OptimizationSettings.Disable();
		}
		else
		{
			OptimizationSettings.Enable();
		}
		RefreshLabels();
	}

	private static void CycleFpsLimit()
	{
		OptimizationConfig.FpsLimit.Value = NextValue(FpsLimitValues, OptimizationConfig.FpsLimit.Value);
		if (OptimizationSettings.IsEnabled)
		{
			OptimizationSettings.ApplyFrameLimit();
		}
		RefreshLabels();
	}

	private static void ToggleVSync()
	{
		OptimizationConfig.VSyncEnabled.Value = !OptimizationConfig.VSyncEnabled.Value;
		if (OptimizationSettings.IsEnabled)
		{
			OptimizationSettings.ApplyVSync();
		}
		RefreshLabels();
	}

	private static void CycleResolutionScale()
	{
		OptimizationConfig.ResolutionScalePercent.Value = NextValue(ResolutionScaleValues, OptimizationConfig.ResolutionScalePercent.Value);
		if (OptimizationSettings.IsEnabled)
		{
			OptimizationSettings.UpdateResolution(force: true);
		}
		RefreshLabels();
	}

	private static void CycleTextureQuality()
	{
		OptimizationConfig.TextureMipmapLimit.Value = NextValue(TextureQualityValues, OptimizationConfig.TextureMipmapLimit.Value);
		ApplyQualityIfEnabled();
		RefreshLabels();
	}

	private static void CycleShadows()
	{
		OptimizationConfig.ShadowMode.Value = (OptimizationConfig.ShadowMode.Value + 1) % 3;
		ApplyQualityIfEnabled();
		RefreshLabels();
	}

	private static void CycleAntiAliasing()
	{
		OptimizationConfig.AntiAliasing.Value = NextValue(AntiAliasingValues, OptimizationConfig.AntiAliasing.Value);
		ApplyQualityIfEnabled();
		RefreshLabels();
	}

	private static void TogglePostProcessing()
	{
		OptimizationConfig.PostProcessingEnabled.Value = !OptimizationConfig.PostProcessingEnabled.Value;
		if (OptimizationSettings.IsEnabled)
		{
			OptimizationSettings.ScanCameras();
		}
		RefreshLabels();
	}

	private static void ToggleReflectionProbes()
	{
		OptimizationConfig.ReflectionProbesEnabled.Value = !OptimizationConfig.ReflectionProbesEnabled.Value;
		ApplyQualityIfEnabled();
		RefreshLabels();
	}

	private static void ApplyQualityIfEnabled()
	{
		if (OptimizationSettings.IsEnabled)
		{
			OptimizationSettings.ApplyQuality();
		}
	}

	internal static void RefreshLabels()
	{
		SetOptionText(_enabledOption, EnabledLabel());
		SetOptionText(_fpsLimitOption, FpsLimitLabel());
		SetOptionText(_vSyncOption, VSyncLabel());
		SetOptionText(_resolutionScaleOption, ResolutionScaleLabel());
		SetOptionText(_textureQualityOption, TextureQualityLabel());
		SetOptionText(_shadowsOption, ShadowsLabel());
		SetOptionText(_antiAliasingOption, AntiAliasingLabel());
		SetOptionText(_postProcessingOption, PostProcessingLabel());
		SetOptionText(_reflectionProbesOption, ReflectionProbesLabel());
	}

	private static string EnabledLabel()
	{
		if (!OptimizationSettings.IsEnabled)
		{
			return "OPTIMIZATION: OFF";
		}
		return "OPTIMIZATION: ON";
	}

	private static string FpsLimitLabel()
	{
		int value = OptimizationConfig.FpsLimit.Value;
		if (value == 0)
		{
			return "FPS LIMIT: GAME DEFAULT";
		}
		return "FPS LIMIT: " + value;
	}

	private static string VSyncLabel()
	{
		if (!OptimizationConfig.VSyncEnabled.Value)
		{
			return "VSYNC: OFF";
		}
		return "VSYNC: ON";
	}

	private static string ResolutionScaleLabel()
	{
		return "RESOLUTION SCALE: " + OptimizationConfig.ResolutionScalePercent.Value + "%";
	}

	private static string TextureQualityLabel()
	{
		int value = Math.Clamp(OptimizationConfig.TextureMipmapLimit.Value, 0, 3);
		return "TEXTURE QUALITY: " + TextureQualityLabels[value];
	}

	private static string ShadowsLabel()
	{
		switch (Math.Clamp(OptimizationConfig.ShadowMode.Value, 0, 2))
		{
		case 0:
			return "SHADOWS: OFF";
		case 1:
			return "SHADOWS: HARD";
		default:
			return "SHADOWS: HARD + SOFT";
		}
	}

	private static string AntiAliasingLabel()
	{
		int value = OptimizationConfig.AntiAliasing.Value;
		if (value == 0)
		{
			return "ANTI-ALIASING: OFF";
		}
		return "ANTI-ALIASING: " + value + "X";
	}

	private static string PostProcessingLabel()
	{
		if (!OptimizationConfig.PostProcessingEnabled.Value)
		{
			return "POST-PROCESSING: OFF";
		}
		return "POST-PROCESSING: ON";
	}

	private static string ReflectionProbesLabel()
	{
		if (!OptimizationConfig.ReflectionProbesEnabled.Value)
		{
			return "REFLECTION PROBES: OFF";
		}
		return "REFLECTION PROBES: ON";
	}

	private static int NextValue(int[] values, int current)
	{
		for (int i = 0; i < values.Length; i++)
		{
			if (values[i] == current)
			{
				return values[(i + 1) % values.Length];
			}
		}
		return values[0];
	}

	private static void SetOptionText(MenuOption menuOption, string text)
	{
		if (menuOption != null)
		{
			menuOption.Text = text;
		}
	}
}
