using System;
using AOT;
using UnityEngine;

public class LLApplicationStateRegister : MonoBehaviour
{
	private delegate void LLNativeDelegate(bool result);

	public static event Action<bool> OnApplicationEnteredBackground;

	public static void Initialize()
	{
		LLActivity.OnChangeVisibleState += ApplicationChangedState;
	}

	[MonoPInvokeCallback(typeof(LLNativeDelegate))]
	private static void ApplicationChangedState(bool result)
	{
		if (LLApplicationStateRegister.OnApplicationEnteredBackground != null)
		{
			result = !result;
			LLApplicationStateRegister.OnApplicationEnteredBackground(result);
		}
	}
}
