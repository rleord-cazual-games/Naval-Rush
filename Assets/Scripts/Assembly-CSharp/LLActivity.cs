using System;
using UnityEngine;

public sealed class LLActivity
{
	private const string METHOD_DEBUG_ENABLE = "LLActivitySetDebugEnable";

	private const string METHOD_CALLBACK_CHANGE_VISIBLE_STATE = "LLActivitySetCallbackChangeVisibleState";

	private const string METHOD_SHOW_TOAST = "LLActivityShowToast";

	private const string METHOD_SHOW_POPUP = "LLActivityShowPopup";

	private const string METHOD_IS_NEED_TO_UPDATE = "LLActivityIsNeedToUpdate";

	private static Action<bool> callbackChangeVisibleState;

	public static bool IsNeedUpdate
	{
		get
		{
			bool flag = false;
			return LLAndroidJavaSingletone<LLActivity>.CallStatic<bool>("LLActivityIsNeedToUpdate", Array.Empty<object>());
		}
	}

	public static event Action<bool> OnChangeVisibleState
	{
		add
		{
			if (callbackChangeVisibleState == null)
			{
				LLAndroidJavaSingletone<LLActivity>.CallStatic("LLActivitySetCallbackChangeVisibleState", LLAndroidJavaCallback.ProxyCallback(InvokeOnChangeVisibleState));
			}
			callbackChangeVisibleState = (Action<bool>)Delegate.Combine(callbackChangeVisibleState, value);
		}
		remove
		{
			callbackChangeVisibleState = (Action<bool>)Delegate.Remove(callbackChangeVisibleState, value);
		}
	}

	public static void SetDebugEnable(bool value)
	{
		LLAndroidJavaSingletone<LLActivity>.CallStatic("LLActivitySetDebugEnable", value);
	}

	public static void ShowToast(string text)
	{
		LLAndroidJavaSingletone<LLActivity>.CallStatic("LLActivityShowToast", text);
	}

	public static void ShowPopup(string title, string message, bool isCancelable, LLAndroidButtonOnPopup[] buttons, bool isBoldAcceptButton = true)
	{
		CustomDebug.Log("ShowPopup " + title + ": " + message);
		int num = Enum.GetNames(typeof(LLAndroidButtonOnPopup.ButtonIndex)).Length;
		int num2 = 0;
		int num3 = 1;
		int num4 = 2;
		AndroidJavaProxy[] array = new AndroidJavaProxy[num];
		string[] array2 = new string[num];
		if (buttons != null)
		{
			for (int i = 0; i < buttons.Length; i++)
			{
				LLAndroidButtonOnPopup lLAndroidButtonOnPopup = buttons[i];
				switch (lLAndroidButtonOnPopup.index)
				{
				case LLAndroidButtonOnPopup.ButtonIndex.Positive:
					array[num2] = LLAndroidJavaCallback.ProxyCallback(lLAndroidButtonOnPopup.clickCallback);
					array2[num2] = lLAndroidButtonOnPopup.label;
					break;
				case LLAndroidButtonOnPopup.ButtonIndex.Negative:
					array[num3] = LLAndroidJavaCallback.ProxyCallback(lLAndroidButtonOnPopup.clickCallback);
					array2[num3] = lLAndroidButtonOnPopup.label;
					break;
				case LLAndroidButtonOnPopup.ButtonIndex.Neutral:
					array[num4] = LLAndroidJavaCallback.ProxyCallback(lLAndroidButtonOnPopup.clickCallback);
					array2[num4] = lLAndroidButtonOnPopup.label;
					break;
				}
			}
		}
		LLAndroidJavaSingletone<LLActivity>.CallStatic("LLActivityShowPopup", title, message, isCancelable, array2, array[num2], array[num3], array[num4], isBoldAcceptButton);
	}

	private static void InvokeOnChangeVisibleState(bool isVisible)
	{
		if (callbackChangeVisibleState != null)
		{
			callbackChangeVisibleState(isVisible);
		}
	}
}
