using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class LLAppsflyerManager
{
	private const string METHOD_INIT = "LLAppsflyerInit";

	private const string METHOD_SET_CONSENT = "LLAppsflyerSetUserConsent";

	private const string METHOD_LOG_RICH_EVENT = "LLAppsflyerLogRichEvent";

	private const string METHOD_LOG_PURCHASE = "LLAppsflyerLogPurchase";

	private const string METHOD_GET_USER_ID = "LLAppsflyerGetUserID";

	private static bool isConsentSpecified;

	public static void SetUserConsent(bool isConsentAvailable)
	{
		LLAndroidJavaSingletone<LLAppsflyerManager>.CallStatic("LLAppsflyerSetUserConsent", true);
		isConsentSpecified = true;
	}

	public static void Initialize()
	{
		if (!isConsentSpecified)
		{
			Debug.LogError("You should call SetUserConsent method before Initialize!");
			Application.Quit();
		}
		else
		{
			LLAndroidJavaSingletone<LLAppsflyerManager>.CallStatic("LLAppsflyerInit", LLAppsflyerSettings.DevKey(), LLAppsflyerSettings.EnableDebug());
		}
	}

	public static void LogEvent(string eventName, string value = null)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("af_param_1", value);
		LogRichEvent(eventName, dictionary);
	}

	public static void LogRichEvent(string eventName, Dictionary<string, string> parameters = null)
	{
		int num = 0;
		string[] array = null;
		string[] array2 = null;
		if (parameters != null)
		{
			num = parameters.Count;
			array = new string[num];
			parameters.Keys.CopyTo(array, 0);
			array2 = new string[num];
			parameters.Values.CopyTo(array2, 0);
		}
		LLAndroidJavaSingletone<LLAppsflyerManager>.CallStatic("LLAppsflyerLogRichEvent", eventName, num, array, array2);
	}

	public static void LogPurchase(string productName, string currencyCode, string price, string transactionId, string androidPurchaseDataJson = "", string androidPurchaseSignature = "", string androidPublicKey = "")
	{
		LLAndroidJavaSingletone<LLAppsflyerManager>.CallStatic("LLAppsflyerLogPurchase", androidPublicKey, androidPurchaseSignature, androidPurchaseDataJson, currencyCode, price);
	}

	public static string LLAppsFlyerGetAppsFlyerUID()
	{
		string empty = string.Empty;
		return LLAndroidJavaSingletone<LLAppsflyerManager>.CallStatic<string>("LLAppsflyerGetUserID", Array.Empty<object>());
	}
}
