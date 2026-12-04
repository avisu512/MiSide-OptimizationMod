using System;
using UnityEngine;

namespace SliceCraft.OptimizationMod;

public class OptimizationRunner : MonoBehaviour
{
	private float _nextCheckTime;

	public OptimizationRunner(IntPtr pointer)
		: base(pointer)
	{
	}

	public OptimizationRunner()
	{
	}

	private void Update()
	{
		if (Time.unscaledTime < _nextCheckTime)
		{
			return;
		}
		_nextCheckTime = Time.unscaledTime + 2f;
		try
		{
			OptimizationSettings.EnforcePeriodic();
		}
		catch (Exception ex)
		{
			if (OptimizationPlugin.ModLog != null)
			{
				OptimizationPlugin.ModLog.LogError((object)("[OptimizationMod] Periodic check failed: " + ex));
			}
		}
	}
}
