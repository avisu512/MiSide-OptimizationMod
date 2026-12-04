using System;
using System.Collections.Generic;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace SliceCraft.OptimizationMod;

internal enum Preset
{
	Low,
	Medium,
	High,
	Default
}

internal static class OptimizationSettings
{
	private static bool _originalsCaptured;

	private static int _originalTargetFps;

	private static int _originalVSyncCount;

	private static ShadowQuality _originalShadows;

	private static float _originalShadowDistance;

	private static int _originalTextureLimit;

	private static int _originalAntiAliasing;

	private static bool _originalReflectionProbes;

	private static readonly List<PostProcessLayer> _disabledPostLayers = new List<PostProcessLayer>();

	private static readonly List<Camera> _hdrCameras = new List<Camera>();

	private static bool _hasBaseResolution;

	private static int _baseWidth;

	private static int _baseHeight;

	private static int _lastAppliedWidth;

	private static int _lastAppliedHeight;

	internal static bool IsEnabled => OptimizationConfig.Enabled.Value;

	// Called from the plugin loader: only applies anything if the mod was left enabled in the config.
	internal static void ApplyOnStartup()
	{
		if (IsEnabled)
		{
			Enable();
		}
	}

	internal static void Enable()
	{
		if (!IsEnabled)
		{
			OptimizationConfig.Enabled.Value = true;
		}
		CaptureOriginals();
		ApplyFrameLimit();
		ApplyVSync();
		ApplyQuality();
		UpdateResolution(force: true);
		ScanCameras();
		LogInfo("Optimization enabled");
	}

	// Gives the game back the values it had before the mod touched anything.
	internal static void Disable()
	{
		OptimizationConfig.Enabled.Value = false;
		try
		{
			if (_originalsCaptured)
			{
				Application.targetFrameRate = _originalTargetFps;
				QualitySettings.vSyncCount = _originalVSyncCount;
				QualitySettings.shadows = _originalShadows;
				QualitySettings.shadowDistance = _originalShadowDistance;
				QualitySettings.masterTextureLimit = _originalTextureLimit;
				QualitySettings.antiAliasing = _originalAntiAliasing;
				QualitySettings.realtimeReflectionProbes = _originalReflectionProbes;
			}
			RestoreResolution();
			RestorePostProcessing();
		}
		catch (Exception arg)
		{
			LogError("Failed to restore the game settings: {0}", arg);
		}
		LogInfo("Optimization disabled, game settings restored");
	}

	private static void CaptureOriginals()
	{
		if (_originalsCaptured)
		{
			return;
		}
		_originalTargetFps = Application.targetFrameRate;
		_originalVSyncCount = QualitySettings.vSyncCount;
		_originalShadows = QualitySettings.shadows;
		_originalShadowDistance = QualitySettings.shadowDistance;
		_originalTextureLimit = QualitySettings.masterTextureLimit;
		_originalAntiAliasing = QualitySettings.antiAliasing;
		_originalReflectionProbes = QualitySettings.realtimeReflectionProbes;
		_originalsCaptured = true;
	}

	internal static void ApplyFrameLimit()
	{
		try
		{
			int fpsLimit = OptimizationConfig.FpsLimit.Value;
			if (fpsLimit == 0)
			{
				LogInfo("FPS limit is not managed by the mod");
				return;
			}
			Application.targetFrameRate = Mathf.Clamp(fpsLimit, -1, 1000);
			LogInfo("FPS limit set to " + Application.targetFrameRate);
		}
		catch (Exception arg)
		{
			LogError("Failed to apply FPS limit: {0}", arg);
		}
	}

	internal static void ApplyVSync()
	{
		try
		{
			QualitySettings.vSyncCount = (OptimizationConfig.VSyncEnabled.Value ? 1 : 0);
			LogInfo("VSync " + (OptimizationConfig.VSyncEnabled.Value ? "enabled" : "disabled"));
		}
		catch (Exception arg)
		{
			LogError("Failed to apply VSync: {0}", arg);
		}
	}

	internal static void ApplyQuality()
	{
		try
		{
			int shadowMode = Mathf.Clamp(OptimizationConfig.ShadowMode.Value, 0, 2);
			QualitySettings.shadows = (ShadowQuality)shadowMode;
			if (shadowMode == 0)
			{
				QualitySettings.shadowDistance = 0f;
			}
			QualitySettings.masterTextureLimit = Mathf.Clamp(OptimizationConfig.TextureMipmapLimit.Value, 0, 3);
			QualitySettings.antiAliasing = Mathf.Clamp(OptimizationConfig.AntiAliasing.Value, 0, 8);
			QualitySettings.realtimeReflectionProbes = OptimizationConfig.ReflectionProbesEnabled.Value;
			LogInfo("Quality settings applied (shadows=" + shadowMode + ", textureLimit=" + QualitySettings.masterTextureLimit + ", AA=" + QualitySettings.antiAliasing + "x, reflectionProbes=" + OptimizationConfig.ReflectionProbesEnabled.Value + ")");
		}
		catch (Exception arg)
		{
			LogError("Failed to apply quality settings: {0}", arg);
		}
	}

	// Scales the render resolution relative to whatever resolution is currently selected in the game.
	// `force` re-reads the percentage from the config even when the screen already shows our scaled size.
	internal static void UpdateResolution(bool force)
	{
		try
		{
			int percent = Mathf.Clamp(OptimizationConfig.ResolutionScalePercent.Value, 25, 100);
			int screenWidth = Screen.width;
			int screenHeight = Screen.height;
			bool screenIsScaled = _hasBaseResolution && screenWidth == _lastAppliedWidth && screenHeight == _lastAppliedHeight;
			if (percent >= 100)
			{
				if (screenIsScaled || (force && _hasBaseResolution && (screenWidth != _baseWidth || screenHeight != _baseHeight)))
				{
					SetResolution(_baseWidth, _baseHeight);
					LogInfo("Resolution restored to " + _baseWidth + "x" + _baseHeight);
				}
				return;
			}
			int num;
			int num2;
			if (screenIsScaled)
			{
				if (!force)
				{
					return;
				}
				num = _baseWidth;
				num2 = _baseHeight;
			}
			else
			{
				num = screenWidth;
				num2 = screenHeight;
				_baseWidth = num;
				_baseHeight = num2;
				_hasBaseResolution = true;
			}
			int num3 = Mathf.Max(64, num * percent / 100);
			int num4 = Mathf.Max(64, num2 * percent / 100);
			if (num3 == _lastAppliedWidth && num4 == _lastAppliedHeight)
			{
				return;
			}
			if (screenWidth == num3 && screenHeight == num4)
			{
				// The screen already runs at the target size (set from the game itself): just remember it.
				_lastAppliedWidth = num3;
				_lastAppliedHeight = num4;
				return;
			}
			SetResolution(num3, num4);
			LogInfo("Resolution scaled to " + num3 + "x" + num4 + " (" + percent + "% of " + num + "x" + num2 + ")");
		}
		catch (Exception arg)
		{
			LogError("Failed to apply resolution scale: {0}", arg);
		}
	}

	private static void SetResolution(int width, int height)
	{
		Screen.SetResolution(width, height, Screen.fullScreenMode);
		_lastAppliedWidth = width;
		_lastAppliedHeight = height;
	}

	private static void RestoreResolution()
	{
		if (!_hasBaseResolution || _lastAppliedWidth == _baseWidth && _lastAppliedHeight == _baseHeight)
		{
			return;
		}
		SetResolution(_baseWidth, _baseHeight);
		LogInfo("Resolution restored to " + _baseWidth + "x" + _baseHeight);
	}

	// The game can spawn cameras and post-process layers at any time (scene loads, mini-games),
	// so they are rescanned on scene load and periodically.
	internal static void ScanCameras()
	{
		try
		{
			bool postProcessingEnabled = OptimizationConfig.PostProcessingEnabled.Value;
			if (!postProcessingEnabled)
			{
				Il2CppArrayBase<PostProcessLayer> array = UnityEngine.Object.FindObjectsOfType<PostProcessLayer>();
				foreach (PostProcessLayer item in array)
				{
					if (!(item == null) && item.enabled && !_disabledPostLayers.Contains(item))
					{
						item.enabled = false;
						_disabledPostLayers.Add(item);
					}
				}
			}
			else
			{
				RestorePostProcessing();
			}
			// Camera.allCameras is broken in this interop assembly (TypeLoadException),
			// FindObjectsOfType works fine.
			Il2CppArrayBase<Camera> array2 = UnityEngine.Object.FindObjectsOfType<Camera>();
			foreach (Camera item2 in array2)
			{
				if (!(item2 == null) && !postProcessingEnabled && item2.allowHDR && !_hdrCameras.Contains(item2))
				{
					item2.allowHDR = false;
					_hdrCameras.Add(item2);
				}
			}
		}
		catch (Exception arg)
		{
			LogError("Failed to scan cameras: {0}", arg);
		}
	}

	private static void RestorePostProcessing()
	{
		for (int num = _disabledPostLayers.Count - 1; num >= 0; num--)
		{
			PostProcessLayer postProcessLayer = _disabledPostLayers[num];
			if (!(postProcessLayer == null))
			{
				postProcessLayer.enabled = true;
			}
			_disabledPostLayers.RemoveAt(num);
		}
		for (int num2 = _hdrCameras.Count - 1; num2 >= 0; num2--)
		{
			Camera camera = _hdrCameras[num2];
			if (!(camera == null))
			{
				camera.allowHDR = true;
			}
			_hdrCameras.RemoveAt(num2);
		}
	}

	internal static void OnSceneLoaded()
	{
		if (!IsEnabled)
		{
			return;
		}
		ApplyQuality();
		UpdateResolution(force: false);
		ScanCameras();
	}

	// The game resets quality values when its own quality preset changes; put ours back.
	internal static void EnforcePeriodic()
	{
		if (!IsEnabled)
		{
			return;
		}
		if (QualitySettings.shadows != (ShadowQuality)Mathf.Clamp(OptimizationConfig.ShadowMode.Value, 0, 2) || QualitySettings.masterTextureLimit != Mathf.Clamp(OptimizationConfig.TextureMipmapLimit.Value, 0, 3) || QualitySettings.antiAliasing != Mathf.Clamp(OptimizationConfig.AntiAliasing.Value, 0, 8) || QualitySettings.realtimeReflectionProbes != OptimizationConfig.ReflectionProbesEnabled.Value)
		{
			LogInfo("Game quality settings changed, reapplying optimization");
			ApplyQuality();
		}
		UpdateResolution(force: false);
		ScanCameras();
	}

	internal static void ApplyPreset(Preset preset)
	{
		switch (preset)
		{
		case Preset.Low:
			OptimizationConfig.VSyncEnabled.Value = false;
			OptimizationConfig.FpsLimit.Value = 60;
			OptimizationConfig.ResolutionScalePercent.Value = 50;
			OptimizationConfig.TextureMipmapLimit.Value = 2;
			OptimizationConfig.ShadowMode.Value = 0;
			OptimizationConfig.AntiAliasing.Value = 0;
			OptimizationConfig.PostProcessingEnabled.Value = false;
			OptimizationConfig.ReflectionProbesEnabled.Value = false;
			break;
		case Preset.Medium:
			OptimizationConfig.VSyncEnabled.Value = false;
			OptimizationConfig.FpsLimit.Value = 60;
			OptimizationConfig.ResolutionScalePercent.Value = 75;
			OptimizationConfig.TextureMipmapLimit.Value = 1;
			OptimizationConfig.ShadowMode.Value = 1;
			OptimizationConfig.AntiAliasing.Value = 0;
			OptimizationConfig.PostProcessingEnabled.Value = false;
			OptimizationConfig.ReflectionProbesEnabled.Value = false;
			break;
		case Preset.High:
			OptimizationConfig.VSyncEnabled.Value = false;
			OptimizationConfig.FpsLimit.Value = 0;
			OptimizationConfig.ResolutionScalePercent.Value = 100;
			OptimizationConfig.TextureMipmapLimit.Value = 0;
			OptimizationConfig.ShadowMode.Value = 1;
			OptimizationConfig.AntiAliasing.Value = 4;
			OptimizationConfig.PostProcessingEnabled.Value = true;
			OptimizationConfig.ReflectionProbesEnabled.Value = false;
			break;
		case Preset.Default:
			OptimizationConfig.VSyncEnabled.Value = true;
			OptimizationConfig.FpsLimit.Value = 0;
			OptimizationConfig.ResolutionScalePercent.Value = 100;
			OptimizationConfig.TextureMipmapLimit.Value = 0;
			OptimizationConfig.ShadowMode.Value = 2;
			OptimizationConfig.AntiAliasing.Value = 4;
			OptimizationConfig.PostProcessingEnabled.Value = true;
			OptimizationConfig.ReflectionProbesEnabled.Value = true;
			break;
		}
		if (preset == Preset.Default)
		{
			// "Game defaults" means: stop touching the game entirely.
			Disable();
			return;
		}
		if (!IsEnabled)
		{
			OptimizationConfig.Enabled.Value = true;
		}
		Enable();
		LogInfo("Applied preset: " + preset);
	}

	private static void LogInfo(string message)
	{
		if (OptimizationPlugin.ModLog != null)
		{
			OptimizationPlugin.ModLog.LogInfo((object)("[OptimizationMod] " + message));
		}
	}

	private static void LogError(string format, object arg)
	{
		if (OptimizationPlugin.ModLog != null)
		{
			OptimizationPlugin.ModLog.LogError((object)("[OptimizationMod] " + string.Format(format, arg)));
		}
	}
}
