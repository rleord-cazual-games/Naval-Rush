using System;
using System.Collections.Generic;
using AOT;

public sealed class LLEeaLocationManager
{
	private delegate void LLEeaLocationNativeDelegateStatus(bool result);

	private const string METHOD_REQUEST_LOCATION = "LLEEALocationManagerRequestLocation";

	private const string METHOD_IS_LOCATION_IN_EEA_OR_UKNOWN = "LLEEALocationManagerIsLocationInEEAOrUknown";

	private const string METHOD_IS_LOCATION_RECEIVED = "LLEEALocationManagerIsLocationReceived";

	private static List<Action<bool>> requestCallbacks = new List<Action<bool>>();

	private static bool isRequestAvailable = true;

	public static bool IsLocationInEeaOrUnknown
	{
		get
		{
			bool flag = true;
			return LLAndroidJavaSingletone<LLEeaLocationManager>.CallStatic<bool>("LLEEALocationManagerIsLocationInEEAOrUknown", Array.Empty<object>());
		}
	}

	public static bool IsLocationReceived
	{
		get
		{
			bool flag = true;
			return LLAndroidJavaSingletone<LLEeaLocationManager>.CallStatic<bool>("LLEEALocationManagerIsLocationReceived", Array.Empty<object>());
		}
	}

	public static void RequestIsEeaLocation(Action<bool> callback)
	{
		requestCallbacks.Add(callback);
		if (isRequestAvailable)
		{
			isRequestAvailable = false;
			LLAndroidJavaSingletone<LLEeaLocationManager>.CallStatic("LLEEALocationManagerRequestLocation", LLPrivacySettings.PublisherId, LLPrivacySettings.MaxSecondsBeforeEeaLocationResponse, LLAndroidJavaCallback.ProxyCallback(LocationReceived));
		}
	}

	[MonoPInvokeCallback(typeof(LLEeaLocationNativeDelegateStatus))]
	private static void LocationReceived(bool result)
	{
		for (int i = 0; i < requestCallbacks.Count; i++)
		{
			if (requestCallbacks[i] != null)
			{
				requestCallbacks[i](result);
			}
		}
		requestCallbacks.Clear();
		isRequestAvailable = true;
	}
}
