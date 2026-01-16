using System;
using UnityEngine;

public class SchedulerTask
{
	public UnityEngine.Object Target;

	public Action Method;

	public float Interval;

	public float Elapsed;

	public bool Autoremove;

	public bool Paused;

	public bool isNeedUnscaledDeltaTime;

	public SchedulerTask(UnityEngine.Object pTarget, Action pName, float pInterval, bool isNeedUseUnscaledDeltaTime)
		: this(pTarget, pName, pInterval, isNeedUseUnscaledDeltaTime, false)
	{
	}

	public SchedulerTask(UnityEngine.Object pTarget, Action pName, float pInterval, bool isNeedUseUnscaledDeltaTime, bool pAutoremove)
	{
		Target = pTarget;
		Method = pName;
		Interval = pInterval;
		Autoremove = pAutoremove;
		Elapsed = 0f;
		Paused = false;
		isNeedUnscaledDeltaTime = isNeedUseUnscaledDeltaTime;
	}

	public void CustomUpdate(float deltaTime)
	{
		if (!(Target != null) || Method == null || Paused)
		{
			return;
		}
		Elapsed += deltaTime;
		if (Elapsed >= Interval)
		{
			Elapsed -= Interval;
			Method();
			if (Autoremove)
			{
				SingletonMonoBehaviour<Scheduler>.Instance.UnscheduleTask(this);
			}
		}
	}

	public float GetRemainingTime()
	{
		return Mathf.Clamp(Interval - Elapsed, 0f, Interval);
	}
}
