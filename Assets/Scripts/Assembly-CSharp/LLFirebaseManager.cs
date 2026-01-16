using System;
using System.Collections.Generic;
using System.Linq;
using AOT;
using UnityEngine;

public sealed class LLFirebaseManager
{
	private delegate void LLFirebaseFetchRemoteConfigNativeDelegate(int remoteConfigFetchStatus);

	private const string METHOD_INIT = "LLFirebaseInit";

	private const string METHOD_SET_CONSENT = "LLFirebaseSetUserConsent";

	private const string METHOD_FETCH_INSTANCE_ID = "LLFirebaseFetchInstanceId";

	private const string METHOD_LOG_EVENT = "LLFirebaseLogEvent";

	private const string METHOD_LOG_EVENT_INT = "LLFirebaseLogEventInt";

	private const string METHOD_LOG_EVENT_PARAMS = "LLFirebaseLogEventParams";

	private const string METHOD_FETCH_INT = "LLFirebaseGetRemoteConfigInt";

	private const string METHOD_FETCH_FLOAT = "LLFirebaseGetRemoteConfigFloat";

	private const string METHOD_FETCH_BYTE_ARRAY = "LLFirebaseFetchRemoteByteArray";

	private const string METHOD_FETCH_BOOL = "LLFirebaseFetchRemoteConfigBool";

	private const string METHOD_FETCH_STRING = "LLFirebaseFetchRemoteConfigString";

	private const string METHOD_SET_USER_PROPERTY = "LLFirebaseSetUserProperty";

	private static Action<string> instanceIdCallback;

	private static bool isFetchCallbackSet;

	private static bool isRemoteConfigDidFetched;

	private static bool isInitialized;

	private static bool isConsentSpecified;

	public static bool IsRemoteConfigDidFetched
	{
		get
		{
			return isRemoteConfigDidFetched;
		}
	}

	public static bool IsInitialized
	{
		get
		{
			return isInitialized;
		}
		private set
		{
			if (isInitialized != value)
			{
				isInitialized = value;
				if (isInitialized && LLFirebaseManager.OnInitialize != null)
				{
					LLFirebaseManager.OnInitialize();
				}
			}
		}
	}

	public static event Action<RemoteConfigFetchStatus> OnRemoteConfigDidFetch;

	public static event Action OnInitialize;

	public static void SetUserConsent(bool isConsentAvailable)
	{
		LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic("LLFirebaseSetUserConsent", true);
		isConsentSpecified = true;
	}

	public static void Initialize()
	{
		if (!isConsentSpecified)
		{
			Debug.LogError("You should call SetUserConsent method before Initialize!");
			Application.Quit();
			return;
		}
		int num = ((LLFirebaseSettings.DefaultValues != null) ? LLFirebaseSettings.DefaultValues.Length : 0);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (num != 0)
		{
			for (int i = 0; i < num; i++)
			{
				list.Add(LLFirebaseSettings.DefaultValues[i].key);
				list2.Add(LLFirebaseSettings.DefaultValues[i].value);
			}
		}
		LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic("LLFirebaseInit", LLFirebaseSettings.CacheExpiration, false, LLAndroidJavaCallback.ProxyCallback(RemoteConfigDidFetch), num, list.ToArray(), list2.ToArray());
		IsInitialized = true;
	}

	public static void FetchInstanceId(Action<string> fetchCallback)
	{
		instanceIdCallback = fetchCallback;
		if (!isFetchCallbackSet)
		{
			isFetchCallbackSet = true;
		}
		LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic("LLFirebaseFetchInstanceId", LLAndroidJavaCallback.ProxyCallback(InstanceIdReceived));
	}

	public static void LogEvent(string name)
	{
		LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic("LLFirebaseLogEvent", name);
	}

	public static void LogEvent(string name, IDictionary<string, object> parameters)
	{
		IEnumerable<string> source = parameters.Select((KeyValuePair<string, object> d) => string.Format("\"{0}\": {1}", d.Key, d.Value.ToString()));
		string text = "{" + string.Join(",", source.ToArray()) + "}";
		LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic("LLFirebaseLogEventParams", name, text);
	}

	public static void LogEvent(string name, int value)
	{
		LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic("LLFirebaseLogEventInt", name, value);
	}

	public static void SetUserProperty(string propertyName, string propertyValue)
	{
		LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic("LLFirebaseSetUserProperty", propertyName, propertyValue);
	}

	public static void SetScreenName(string screenName, string screenClass)
	{
	}

	public static float GetRemoteSettingsFloat(string key)
	{
		float num = 0f;
		return LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic<float>("LLFirebaseGetRemoteConfigFloat", new object[1] { key });
	}

	public static int GetRemoteSettingsInt(string key)
	{
		int num = 0;
		return LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic<int>("LLFirebaseGetRemoteConfigInt", new object[1] { key });
	}

	public static bool GetRemoteSettingsBool(string key)
	{
		bool flag = false;
		return LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic<bool>("LLFirebaseFetchRemoteConfigBool", new object[1] { key });
	}

	public static string GetRemoteSettingsString(string key)
	{
		string empty = string.Empty;
		return LLAndroidJavaSingletone<LLFirebaseManager>.CallStatic<string>("LLFirebaseFetchRemoteConfigString", new object[1] { key });
	}

	[MonoPInvokeCallback(typeof(LLFirebaseFetchRemoteConfigNativeDelegate))]
	private static void RemoteConfigDidFetch(int remoteConfigStatus)
	{
		isRemoteConfigDidFetched = true;
		if (LLFirebaseManager.OnRemoteConfigDidFetch != null)
		{
			LLFirebaseManager.OnRemoteConfigDidFetch((RemoteConfigFetchStatus)remoteConfigStatus);
		}
	}

	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void InstanceIdReceived(string instanceID)
	{
		if (instanceIdCallback != null)
		{
			instanceIdCallback(instanceID);
		}
	}
}
