using System;
using System.Collections.Generic;
using System.Reflection;
using AOT;
using MiniJSON;
using UnityEngine;

public sealed class LLStoreManager
{
	private delegate void LLStoreManagerProductDelegate(string productID, bool isValidProduct);

	private delegate void LLStoreManagerPurchaseSuccessDelegate(LLPurchaseCallbackInfo purchaseInfo);

	private delegate void LLStoreManagerPurchaseFailedDelegate(string productID, string rewardID);

	private delegate void LLStoreManagerRestoreDelegate(bool status);

	public const string DEVELOPER_PAYLOAD_FIELD_AF_ID = "appsflyer_id";

	public const string DEVELOPER_PAYLOAD_FIELD_AD_ID = "advertising_id";

	public const string DEVELOPER_PAYLOAD_OS_VERSION = "os_version";

	public const string DEVELOPER_PAYLOAD_APP_VERSION = "app_version";

	private const string METHOD_REGISTER_CALLBACKS = "LLStoreManagerRegisterCallbacks";

	private const string METHOD_REQUEST_PRODUCTS = "LLStoreManagerRequestProducts";

	private const string METHOD_SET_CONSUMABLE_PRODUCTS = "LLStoreManagerSetConsumableProducts";

	private const string METHOD_PURCHASE_PRODUCT = "LLStoreManagerPurchaseProduct";

	private const string METHOD_IS_AVAILABLE_PRODUCT = "LLStoreManagerIsAvailableProduct";

	private const string METHOD_LOCALIZED_PRICE_PRODUCT = "LLStoreManagerLocalizedPriceProduct";

	private const string METHOD_PRICE_CURRENCY_CODE_PRODUCT = "LLStoreManagerPriceCurrencyCodeProduct";

	private const string METHOD_LOCALIZED_TITLE_PRODUCT = "LLStoreManagerLocalizedTitleProduct";

	private const string METHOD_LOCALIZED_DESCRIPTION_PRODUCT = "LLStoreManagerLocalizedDescriptionProduct";

	private const string METHOD_REAL_PRICE_PRODUCT = "LLStoreManagerRealPriceProduct";

	private const string METHOD_RESTORE_PURCHASES = "LLStoreManagerRestorePurchases";

	private const string METHOD_CAN_MAKE_PURCHASE = "LLStoreManagerCanMakePurchase";

	private const string METHOD_GET_PURCHASE_SIGNATURE = "LLStoreManagerGetPurchaseSignature";

	private const string METHOD_GET_PURCHASE_DATA = "LLStoreManagerGetPurchaseData";

	private const string METHOD_LOAD_OWNED_SUBS = "LLStoreManagerLoadOwnedSubs";

	private const string METHOD_SET_SUBSCRIPTIONS = "LLStoreManagerSetSubscriptions";

	private const string METHOD_SUBSCRIPTION_FOR_ID = "LLStoreManagerSubscriptionForID";

	private const string METHOD_SUBSCRIPTION_FOR_DATE = "LLStoreManagerSubscriptionForDate";

	private const string METHOD_LAST_SUBSCRIPTION = "LLStoreManagerLastSubscription";

	private const string METHOD_IS_SUBSCRIPTION_TRIAL = "LLStoreManagerIsSubscriptionTrial";

	private const string METHOD_IS_PURCHASE_HISTORY_SUPPORTED = "LLStoreManagerIsPurchaseHistorySupported";

	private const string METHOD_SET_DEVELOPER_PAYLOAD = "LLStoreManagerSetDeveloperPayload";

	public static List<LLPurchaseCallbackInfo> purchaseSuccessfulResultsWhenNoReceiveProducts = new List<LLPurchaseCallbackInfo>();

	private static bool isInitialized = false;

	public static string AppStoreReceipt
	{
		get
		{
			return string.Empty;
		}
	}

	public static event Action<string, bool> OnReceiveProduct;

	public static event Action<PurchaseCallbackInfo> OnPurchaseSuccessful;

	public static event Action<string, string> OnPurchaseFailed;

	public static event Action<bool> OnRestoreComplete;

	public static event Action<bool> OnHistoryLoaded;

	public static void Initialize()
	{
		if (!isInitialized)
		{
			LLAndroidJavaSingletone<LLStoreManager>.CallStatic("LLStoreManagerRegisterCallbacks", LLAndroidJavaCallback.ProxyCallback(ReceiveProduct), LLAndroidJavaCallback.ProxyCallback(PurchaseSuccessfulAndroid), LLAndroidJavaCallback.ProxyCallback(PurchaseFailed), LLAndroidJavaCallback.ProxyCallback(RestoreComplete), LLAndroidJavaCallback.ProxyCallback(HistoryLoaded));
			isInitialized = true;
		}
	}

	public static void RequestProducts(string[] productIDs)
	{
		Initialize();
		int num = ((productIDs != null) ? productIDs.Length : 0);
		LLAndroidJavaSingletone<LLStoreManager>.CallStatic("LLStoreManagerRequestProducts", productIDs, num);
	}

	public static void SetConsumableProducts(string[] productIDs)
	{
		Initialize();
		int num = ((productIDs != null) ? productIDs.Length : 0);
		LLAndroidJavaSingletone<LLStoreManager>.CallStatic("LLStoreManagerSetConsumableProducts", productIDs, num);
	}

	public static void SetSubscriptions(string[] subscriptionIDs)
	{
		Initialize();
		int num = ((subscriptionIDs != null) ? subscriptionIDs.Length : 0);
		LLAndroidJavaSingletone<LLStoreManager>.CallStatic("LLStoreManagerSetSubscriptions", subscriptionIDs, num);
	}

	public static void LoadOwnedSubsAndroid()
	{
		Initialize();
		LLAndroidJavaSingletone<LLStoreManager>.CallStatic("LLStoreManagerLoadOwnedSubs");
	}

	public static bool IsPurchaseHistorySupported()
	{
		Initialize();
		bool flag = true;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<bool>("LLStoreManagerIsPurchaseHistorySupported", Array.Empty<object>());
	}

	public static void SetPurchaseDeveloperPayload(Dictionary<string, string> payload)
	{
		Initialize();
		string text = JSONSerializer.Serialize(payload);
		LLAndroidJavaSingletone<LLStoreManager>.CallStatic("LLStoreManagerSetDeveloperPayload", text);
	}

	public static void PurchaseProduct(string productID, string rewardID)
	{
		Initialize();
		LLAndroidJavaSingletone<LLStoreManager>.CallStatic("LLStoreManagerPurchaseProduct", productID, rewardID);
	}

	public static bool IsAvailableProduct(string productID)
	{
		Initialize();
		bool flag = true;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<bool>("LLStoreManagerIsAvailableProduct", new object[1] { productID });
	}

	public static string LocalizedPriceProduct(string productID)
	{
		Initialize();
		string empty = string.Empty;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerLocalizedPriceProduct", new object[1] { productID });
	}

	public static string PriceCurrencyCodeProduct(string productID)
	{
		Initialize();
		string empty = string.Empty;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerPriceCurrencyCodeProduct", new object[1] { productID });
	}

	public static string CountryCodeProduct(string productID)
	{
		Initialize();
		return string.Empty;
	}

	public static string LocalizedTitleProduct(string productID)
	{
		Initialize();
		string empty = string.Empty;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerLocalizedTitleProduct", new object[1] { productID });
	}

	public static string LocalizedDescriptionProduct(string productID)
	{
		Initialize();
		string empty = string.Empty;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerLocalizedDescriptionProduct", new object[1] { productID });
	}

	public static string RealPriceProduct(string productID)
	{
		Initialize();
		string empty = string.Empty;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerRealPriceProduct", new object[1] { productID });
	}

	public static void RestorePurchases()
	{
		Initialize();
		LLAndroidJavaSingletone<LLStoreManager>.CallStatic("LLStoreManagerRestorePurchases");
	}

	public static bool CanMakePurchase()
	{
		Initialize();
		bool flag = true;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<bool>("LLStoreManagerCanMakePurchase", Array.Empty<object>());
	}

	public static bool IsPurchasesInSandbox()
	{
		Initialize();
		return false;
	}

	public static SubscriptionResult SubscriptionForID(string subscriptionID)
	{
		Initialize();
		SubscriptionResult subscriptionResult = default(SubscriptionResult);
		string json = LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerSubscriptionForID", new object[1] { subscriptionID });
		return CollectSubscriptionResultFromAndroid(json);
	}

	public static SubscriptionResult SubscriptionForDate(DateTime date)
	{
		Initialize();
		SubscriptionResult subscriptionResult = default(SubscriptionResult);
		double num = ConvertToUnixTimestamp(date);
		string json = LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerSubscriptionForDate", new object[1] { num });
		return CollectSubscriptionResultFromAndroid(json);
	}

	public static SubscriptionResult LastSubscription()
	{
		Initialize();
		SubscriptionResult subscriptionResult = default(SubscriptionResult);
		string json = LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerLastSubscription", Array.Empty<object>());
		return CollectSubscriptionResultFromAndroid(json);
	}

	public static bool IsSubscriptionTrial(string productID)
	{
		Initialize();
		bool flag = true;
		return LLAndroidJavaSingletone<LLStoreManager>.CallStatic<bool>("LLStoreManagerIsSubscriptionTrial", new object[1] { productID });
	}

	public static void SendSubscriptionPurchaseEvent(string productId, string transactionId = "", bool isOnStart = true)
	{
		if (!LLStoreSettings.SubscriptionStoreItemsIDs.Contains(productId))
		{
			return;
		}
		string appsFlyerId = string.Empty;
		Type type = Type.GetType("LLAppsflyerManager");
		if (type != null)
		{
			object obj = null;
			MethodInfo method = type.GetMethod("LLAppsFlyerGetAppsFlyerUID");
			if (method != null)
			{
				obj = method.Invoke(type, null);
			}
			appsFlyerId = (string)obj;
		}
		string idfa = string.Empty;
		Application.RequestAdvertisingIdentifierAsync(delegate(string newAdvertisingId, bool trackingEnabled, string error)
		{
			if (!string.IsNullOrEmpty(newAdvertisingId))
			{
				idfa = newAdvertisingId;
			}
		});
		SubscriptionVerificationRequestValues subscriptionVerificationRequestValues = new SubscriptionVerificationRequestValues();
		subscriptionVerificationRequestValues.appsFlyerId = appsFlyerId;
		subscriptionVerificationRequestValues.idfa = idfa;
		subscriptionVerificationRequestValues.appId = LLStoreSettings.ITunesAppId;
		subscriptionVerificationRequestValues.appVersion = Application.version;
		subscriptionVerificationRequestValues.osVersion = DeviceInfo.OperationSystemVersion;
		subscriptionVerificationRequestValues.receiptData = AppStoreReceipt;
		subscriptionVerificationRequestValues.currency = PriceCurrencyCodeProduct(productId);
		subscriptionVerificationRequestValues.priceValue = RealPriceProduct(productId);
		subscriptionVerificationRequestValues.countryCode = CountryCodeProduct(productId);
		subscriptionVerificationRequestValues.productId = productId;
		subscriptionVerificationRequestValues.transactionId = transactionId;
		subscriptionVerificationRequestValues.onStart = isOnStart;
		SubscriptionVerificationRequestValues valuesObject = subscriptionVerificationRequestValues;
		GameObject gameObject = new GameObject("LLNetworkHelper");
		LLNetworkHelper lLNetworkHelper = gameObject.AddComponent<LLNetworkHelper>();
		lLNetworkHelper.SendSubscriptionPurchaseEvent(valuesObject);
	}

	public static DateTime ConvertFromUnixTimestamp(double timestamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(timestamp);
	}

	public static double ConvertToUnixTimestamp(DateTime date)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		return Math.Floor((date.ToUniversalTime() - dateTime).TotalSeconds);
	}

	private static SubscriptionResult CollectSubscriptionResultFromAndroid(string json)
	{
		SubscriptionResult result = default(SubscriptionResult);
		if (!string.IsNullOrEmpty(json))
		{
			LLSubscriptionResultAndroid lLSubscriptionResultAndroid = JsonConvert.DeserializeObject<LLSubscriptionResultAndroid>(json);
			result.productID = lLSubscriptionResultAndroid.productID;
			result.subscriptionID = lLSubscriptionResultAndroid.orderID;
			result.nextSubscriptionID = string.Empty;
			result.purchaseDate = ConvertFromUnixTimestamp(lLSubscriptionResultAndroid.purchaseDate);
			result.expirationDate = ConvertFromUnixTimestamp(lLSubscriptionResultAndroid.expirationDate);
		}
		return result;
	}

	private static void NotifyPurchaseSuccessful(PurchaseCallbackInfo purchaseInfo)
	{
		if (LLStoreManager.OnPurchaseSuccessful != null)
		{
			LLStoreManager.OnPurchaseSuccessful(purchaseInfo);
		}
	}

	[MonoPInvokeCallback(typeof(LLStoreManagerProductDelegate))]
	private static void ReceiveProduct(string productID, bool isValidProduct)
	{
		if (LLStoreManager.OnReceiveProduct != null)
		{
			LLStoreManager.OnReceiveProduct(productID, isValidProduct);
		}
		if (isValidProduct)
		{
			int num = purchaseSuccessfulResultsWhenNoReceiveProducts.FindIndex((LLPurchaseCallbackInfo obj) => obj.productID.Equals(productID));
			if (num >= 0)
			{
				LLPurchaseCallbackInfo lLPurchaseCallbackInfo = purchaseSuccessfulResultsWhenNoReceiveProducts[num];
				SendSubscriptionPurchaseEvent(lLPurchaseCallbackInfo.productID, lLPurchaseCallbackInfo.transactionID, false);
				purchaseSuccessfulResultsWhenNoReceiveProducts.RemoveAt(num);
			}
		}
	}

	[MonoPInvokeCallback(typeof(LLStoreManagerPurchaseSuccessDelegate))]
	private static void PurchaseSuccessful(LLPurchaseCallbackInfo nativePurchaseInfo)
	{
		PurchaseCallbackInfo purchaseInfo = new PurchaseCallbackInfo(nativePurchaseInfo.productID, nativePurchaseInfo.rewardID, nativePurchaseInfo.transactionID, nativePurchaseInfo.transactionState, nativePurchaseInfo.validationState, new LLPurchaseDataAndroid
		{
			signature = string.Empty,
			purchaseDataJson = string.Empty
		});
		NotifyPurchaseSuccessful(purchaseInfo);
		if (IsAvailableProduct(nativePurchaseInfo.productID))
		{
			SendSubscriptionPurchaseEvent(nativePurchaseInfo.productID, nativePurchaseInfo.transactionID, false);
		}
		else
		{
			purchaseSuccessfulResultsWhenNoReceiveProducts.Add(nativePurchaseInfo);
		}
	}

	private static void PurchaseSuccessfulAndroid(string productID, string rewardID, int transactionState, int validationState)
	{
		LLPurchaseDataAndroid dataAndroid = new LLPurchaseDataAndroid
		{
			signature = string.Empty,
			purchaseDataJson = string.Empty
		};
		dataAndroid.signature = LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerGetPurchaseSignature", new object[1] { productID });
		dataAndroid.purchaseDataJson = LLAndroidJavaSingletone<LLStoreManager>.CallStatic<string>("LLStoreManagerGetPurchaseData", new object[1] { productID });
		PurchaseCallbackInfo purchaseInfo = new PurchaseCallbackInfo(productID, rewardID, string.Empty, (LLTransactionState)transactionState, (LLPurchaseValidationState)validationState, dataAndroid);
		NotifyPurchaseSuccessful(purchaseInfo);
	}

	[MonoPInvokeCallback(typeof(LLStoreManagerPurchaseFailedDelegate))]
	private static void PurchaseFailed(string productID, string rewardID)
	{
		if (LLStoreManager.OnPurchaseFailed != null)
		{
			LLStoreManager.OnPurchaseFailed(productID, rewardID);
		}
	}

	[MonoPInvokeCallback(typeof(LLStoreManagerRestoreDelegate))]
	private static void RestoreComplete(bool isSuccessful)
	{
		if (LLStoreManager.OnRestoreComplete != null)
		{
			LLStoreManager.OnRestoreComplete(isSuccessful);
		}
	}

	private static void HistoryLoaded(bool isSuccessful)
	{
		if (LLStoreManager.OnHistoryLoaded != null)
		{
			LLStoreManager.OnHistoryLoaded(isSuccessful);
		}
	}
}
