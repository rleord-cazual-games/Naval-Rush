using System;
using System.Collections.Generic;
using AOT;

public static class LLSystemPopupManager
{
	private delegate void LLSystemPopupManagerDelegate(string str);

	private static bool initialized = false;

	private static Dictionary<string, Action> sendersCallback = new Dictionary<string, Action>();

	public static void ShowPopupWithoutButtons(string title, string message)
	{
		Initialize();
	}

	public static void HidePopupWithoutButtons()
	{
		Initialize();
	}

	public static void ShowPopUp(string title, string message, string buttonTitle, Action callback = null)
	{
		Initialize();
	}

	public static void ShowPopUpWithTwoButtons(string title, string message, string firstButtonTitle, string secondButtonTitle, Action firstButtonCallback = null, Action secondButtonCallback = null, bool isVerticalLayout = true)
	{
		Initialize();
	}

	private static void Initialize()
	{
		if (!initialized)
		{
			initialized = true;
		}
	}

	private static string CheckText(string value)
	{
		return (!string.IsNullOrEmpty(value)) ? LocalisationManager.LocalizedStringOrSource(value) : string.Empty;
	}

	private static string CheckCallback(Action callback)
	{
		string text = string.Empty;
		if (callback != null)
		{
			text = Guid.NewGuid().ToString();
			sendersCallback.Add(text, callback);
		}
		return text;
	}

	[MonoPInvokeCallback(typeof(LLSystemPopupManagerDelegate))]
	private static void PopUpManagerCallback(string callbackName)
	{
		if (!string.IsNullOrEmpty(callbackName) && sendersCallback.ContainsKey(callbackName))
		{
			Action action = sendersCallback[callbackName];
			if (action != null)
			{
				action();
			}
			sendersCallback.Remove(callbackName);
		}
	}
}
