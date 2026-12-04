using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace SliceCraft.OptimizationMod;

[BepInPlugin(OptimizationPlugin.Guid, OptimizationPlugin.Name, OptimizationPlugin.Version)]
[BepInDependency("SliceCraft.MenuLib")]
public class OptimizationPlugin : BasePlugin
{
	public const string Guid = "SliceCraft.OptimizationMod";

	public const string Name = "Optimization Mod";

	public const string Version = "1.1.0";

	internal static ManualLogSource ModLog;

	public override void Load()
	{
		ModLog = ((BasePlugin)this).Log;
		OptimizationConfig.Initialize(((BasePlugin)this).Config);
		ClassInjector.RegisterTypeInIl2Cpp<OptimizationRunner>();
		GameObject gameObject = new GameObject("SliceCraft.OptimizationModRunner");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		gameObject.AddComponent<OptimizationRunner>();
		SceneManager.sceneLoaded += (UnityAction<Scene, LoadSceneMode>)OnSceneLoaded;
		OptimizationMenu.RegisterMenuBuilder();
		OptimizationSettings.ApplyOnStartup();
		ModLog.LogInfo((object)("Plugin " + Guid + " is loaded!"));
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		OptimizationSettings.OnSceneLoaded();
	}
}
