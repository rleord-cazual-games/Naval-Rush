using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : SingletonMonoBehaviour<ShopManager>
{
	[SerializeField]
	private List<ShopItem> availableInApps;

	private ShopItemSubscription weekSubscriptionShopItem;

	private ShopItemSubscription monthSubscriptionShopItem;

	private ShopItemSubscription yearSubscriptionShopItem;

	private List<ShopItem> currentPurchaseItems = new List<ShopItem>();

	private Action<bool> restoreCallback;

	private Dictionary<ShopItemType, ShopItem> shopItems = new Dictionary<ShopItemType, ShopItem>();

	private bool isAllProductsReceived;

	public List<ShopItem> AvailableInApps
	{
		get
		{
			return availableInApps;
		}
	}

	public bool IsPurchasesInSandbox
	{
		get
		{
			bool flag = true;
			return LLStoreManager.IsPurchasesInSandbox();
		}
	}

	public bool IsTrialActivated
	{
		get
		{
			return !(ShopItemByType(ShopItemType.SubscriptionWeekly) as ShopItemSubscription).IsTrial;
		}
	}

	private bool IsAllProductsReceived
	{
		get
		{
			ShopItem[] array = AvailableInApps.ToArray();
			ShopItem[] array2 = array;
			foreach (ShopItem shopItem in array2)
			{
				if (!LLStoreManager.IsAvailableProduct(shopItem.ProductID) && !shopItem.IsExcludeProductID)
				{
					return false;
				}
			}
			if (!isAllProductsReceived)
			{
				isAllProductsReceived = true;
				if (ShopManager.OnAllProductsReceived != null)
				{
					ShopManager.OnAllProductsReceived();
				}
				string text = string.Empty;
				string activeSubscription = SingletonMonoBehaviour<SubscriptionManager>.Instance.ActiveSubscription;
				ShopItemSubscription shopItemSubscription = ShopItemByType(ShopItemType.SubscriptionWeekly) as ShopItemSubscription;
				ShopItemSubscription shopItemSubscription2 = ShopItemByType(ShopItemType.SubscriptionMonthly) as ShopItemSubscription;
				ShopItemSubscription shopItemSubscription3 = ShopItemByType(ShopItemType.SubscriptionYearly) as ShopItemSubscription;
				if (!string.IsNullOrEmpty(activeSubscription))
				{
					if (shopItemSubscription.ShopItemID == activeSubscription)
					{
						text = shopItemSubscription.ProductID;
					}
					else if (shopItemSubscription2.ShopItemID == activeSubscription)
					{
						text = shopItemSubscription2.ProductID;
					}
					else if (shopItemSubscription3.ShopItemID == activeSubscription)
					{
						text = shopItemSubscription3.ProductID;
					}
					if (!string.IsNullOrEmpty(text))
					{
						LLStoreManager.SendSubscriptionPurchaseEvent(text, string.Empty);
					}
				}
			}
			return true;
		}
	}

	public static event Action OnTransactionCompleted;

	public static event Action OnAllProductsReceived;

	public static event Action OnPurchasesRestored;

	protected override void Awake()
	{
		base.Awake();
		int i = 0;
		for (int count = availableInApps.Count; i < count; i++)
		{
			ShopItem shopItem = availableInApps[i];
			if (!shopItems.ContainsKey(shopItem.Type))
			{
				shopItems.Add(shopItem.Type, shopItem);
			}
			else
			{
				CustomDebug.LogWarning("Duplicated shop items in ShopManager AvailableInApps list!");
			}
		}
		SetAndroidStoreItemIds();
		LLStoreManager.Initialize();
		InAppPurchasesRequest(AvailableInApps);
		Application.RequestAdvertisingIdentifierAsync(delegate(string advertisingId, bool trackingEnabled, string error)
		{
			LLStoreManager.SetPurchaseDeveloperPayload(new Dictionary<string, string>
			{
				{
					"appsflyer_id",
					LLAppsflyerManager.LLAppsFlyerGetAppsFlyerUID()
				},
				{ "advertising_id", advertisingId },
				{
					"app_version",
					Application.version
				},
				{
					"os_version",
					DeviceInfo.OperationSystemVersion
				}
			});
		});
	}

	private void OnEnable()
	{
		LLStoreManager.OnPurchaseFailed += LLStoreManager_OnPurchaseFailed;
		LLStoreManager.OnPurchaseSuccessful += LLStoreManager_OnPurchaseSuccessful;
		LLStoreManager.OnReceiveProduct += LLStoreManager_OnReceiveProduct;
		LLStoreManager.OnRestoreComplete += LLStoreManager_OnRestoreComplete;
	}

	private void OnDisable()
	{
		LLStoreManager.OnPurchaseFailed -= LLStoreManager_OnPurchaseFailed;
		LLStoreManager.OnPurchaseSuccessful -= LLStoreManager_OnPurchaseSuccessful;
		LLStoreManager.OnReceiveProduct -= LLStoreManager_OnReceiveProduct;
		LLStoreManager.OnRestoreComplete -= LLStoreManager_OnRestoreComplete;
	}

	public bool CanMakePurchase()
	{
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			return false;
		}
		return true;
	}

	public void PurchaseProduct(ShopItem item)
	{
		if (item.IsDataReceived && !currentPurchaseItems.Exists((ShopItem t) => t.ProductID.Equals(item.ProductID)))
		{
			currentPurchaseItems.Add(item);
			LLStoreManager.PurchaseProduct(item.ProductID, null);
		}
	}

	public void RestorePurchases(Action<bool> callback)
	{
		restoreCallback = callback;
		LLStoreManager.RestorePurchases();
		if (ShopManager.OnPurchasesRestored != null)
		{
			ShopManager.OnPurchasesRestored();
		}
	}

	public ShopItem ShopItemByType(ShopItemType currentType)
	{
		ShopItem value = null;
		if (!shopItems.TryGetValue(currentType, out value))
		{
			CustomDebug.LogWarning("ShopManager does not contain item with type " + currentType);
		}
		return value;
	}

	private void SetAndroidStoreItemIds()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < AvailableInApps.Count; i++)
		{
			if (AvailableInApps[i] is ShopItemSubscription)
			{
				list2.Add(AvailableInApps[i].ProductID);
			}
			else if (AvailableInApps[i].IsConsumable)
			{
				list.Add(AvailableInApps[i].ProductID);
			}
		}
		SetConsumableItems(list);
		SetSubscriptionItems(list2);
	}

	private void SetConsumableItems(List<string> ids)
	{
		LLStoreManager.SetConsumableProducts(ids.ToArray());
	}

	private void SetSubscriptionItems(List<string> ids)
	{
		LLStoreManager.SetSubscriptions(ids.ToArray());
	}

	private void InAppPurchasesRequest(List<ShopItem> itemsList)
	{
		List<string> list = new List<string>();
		foreach (ShopItem items in itemsList)
		{
			list.Add(items.ProductID);
		}
		LLStoreManager.RequestProducts(list.ToArray());
	}

	private void LLStoreManager_OnReceiveProduct(string productID, bool isValid)
	{
		Debug.Log("### received" + productID + isValid);
		if (!string.IsNullOrEmpty(productID) && isValid)
		{
			foreach (ShopItem availableInApp in availableInApps)
			{
				if (availableInApp.ProductID.Equals(productID) && !availableInApp.IsDataReceived)
				{
					availableInApp.IsDataReceived = true;
					availableInApp.UpdatePrice();
				}
			}
		}
		bool flag = IsAllProductsReceived;
	}

	private void LLStoreManager_OnPurchaseSuccessful(PurchaseCallbackInfo purchaseInfo)
	{
		ShopItem[] array = AvailableInApps.ToArray();
		ShopItem[] array2 = array;
		foreach (ShopItem shopItem in array2)
		{
			if (shopItem.ProductID.Equals(purchaseInfo.productID))
			{
				currentPurchaseItems.Remove(shopItem);
				shopItem.PurchaseComplete(purchaseInfo.transactionState, purchaseInfo.validationState);
			}
		}
		if (ShopManager.OnTransactionCompleted != null)
		{
			ShopManager.OnTransactionCompleted();
		}
	}

	private void LLStoreManager_OnPurchaseFailed(string productID, string rewardID)
	{
		ShopItem[] array = currentPurchaseItems.ToArray();
		ShopItem[] array2 = array;
		foreach (ShopItem shopItem in array2)
		{
			if (shopItem.ProductID.Equals(productID))
			{
				shopItem.PurchaseFailed();
			}
		}
		currentPurchaseItems.Clear();
	}

	private void LLStoreManager_OnRestoreComplete(bool succeded)
	{
		if (restoreCallback != null)
		{
			restoreCallback(succeded);
			restoreCallback = null;
		}
	}
}
