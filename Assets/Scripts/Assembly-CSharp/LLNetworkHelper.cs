using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class LLNetworkHelper : MonoBehaviour
{
	private static string SERVER_URI_FOR_PURCHASE_MESSAGE = "https://bniuxj02n8.execute-api.eu-central-1.amazonaws.com/stable/ios-client-data";

	public void SendSubscriptionPurchaseEvent(SubscriptionVerificationRequestValues valuesObject, Action<bool> callback = null)
	{
		StartCoroutine(SendSubscriptionPurchaseEventCoroutines(valuesObject, callback));
	}

	private IEnumerator SendSubscriptionPurchaseEventCoroutines(SubscriptionVerificationRequestValues valuesObject, Action<bool> callback = null)
	{
		StringBuilder rawDataStringBuilder = new StringBuilder("{");
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.appsFlyerId, valuesObject.appsFlyerId);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.idfa, valuesObject.idfa);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.priceValue, valuesObject.priceValue);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.currency, valuesObject.currency);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.countryCode, valuesObject.countryCode);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.osVersion, valuesObject.osVersion);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.appVersion, valuesObject.appVersion);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.appId, valuesObject.appId);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.productId, valuesObject.productId);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.receiptData, valuesObject.receiptData);
		rawDataStringBuilder.AppendFormat("\"{0}\":\"{1}\",", SubscriptionVerificationRequestKeys.transactionId, valuesObject.transactionId);
		rawDataStringBuilder.AppendFormat("\"{0}\":{1}", SubscriptionVerificationRequestKeys.onStart, valuesObject.onStart.ToString().ToLower());
		rawDataStringBuilder.Append("}");
		string rawDataString = rawDataStringBuilder.ToString();
		byte[] rawDataBytes = Encoding.UTF8.GetBytes(rawDataString);
		UnityWebRequest request = new UnityWebRequest(SERVER_URI_FOR_PURCHASE_MESSAGE, "POST");
		request.SetRequestHeader("Content-Type", "application/json");
		request.SetRequestHeader("Accept", "text/json");
		request.chunkedTransfer = false;
		UploadHandler uploadHandler = new UploadHandlerRaw(rawDataBytes);
		request.uploadHandler = uploadHandler;
		yield return request.SendWebRequest();
		if (request.isDone && request.responseCode == 200)
		{
			CustomDebug.Log("=======Success!!!");
			if (callback != null)
			{
				callback(true);
			}
			yield break;
		}
		CustomDebug.Log("===Failed subscription validation event. Status Code: " + request.responseCode + " error: " + (request.error ?? string.Empty));
		CustomDebug.Log("=======Failed!!!!");
		if (callback != null)
		{
			callback(false);
		}
	}
}
