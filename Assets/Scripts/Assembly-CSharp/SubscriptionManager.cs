using System;
using UnityEngine;

public class SubscriptionManager : SingletonMonoBehaviour<SubscriptionManager>
{
	private TimeSpan cheatedTime;

	private const int USER_TIME_MINUTES_OFFSET = 5;

	[SerializeField]
	[Range(0f, 1f)]
	private float diamondCoinsMultiplier;

	[SerializeField]
	[Range(0f, 1f)]
	private float diamondOfflineRewardMultiplier;

	private const float CHECK_ACTIVE_SUBSCRIPTION_INTERVAL = 180f;

	private const float START_SUBSCRIPTION_CHECK_INTERVAL = 0.2f;

	private const string NO_SUBSCRIPTION_STRING = "simple";

	private const string SHOP_ITEM_ID_FIRST_SUBSTRING = "diamond";

	[SerializeField]
	private int coinsForDay = 1000;

	[SerializeField]
	private int gemsForDay = 100;

	[SerializeField]
	private string privacyPolicyLink;

	[SerializeField]
	private string privacyPolicyTitle;

	[SerializeField]
	private string termsOfUseLink;

	[SerializeField]
	private string termsOfUseTitle;

	[SerializeField]
	private string subscriptionLink;

	[SerializeField]
	private string subscriptionLinkAndroid;

	[SerializeField]
	private string subscriptionTitle;

	private ShopManager cachedShopManager;

	private bool isFakeSubscriptionActive;

	private bool isLastSubscritionChangingAvailable = true;

	private float startSubscriptionTimer;

	private float checkSubscriptionTimer;

	public TimeState CurrentTimeState { get; private set; }

	private TimeSpan CheatedTime
	{
		get
		{
			return cheatedTime;
		}
		set
		{
			cheatedTime = value;
			bool flag = cheatedTime.TotalMinutes > 5.0;
			CurrentTimeState = ((!flag) ? TimeState.Normal : TimeState.Cheated);
		}
	}

	public DateTime RealUtcTime
	{
		get
		{
			return DateTime.UtcNow.Subtract(CheatedTime);
		}
	}

	public DateTime LastRealUtcTime
	{
		get
		{
			return CustomPlayerPrefs.GetDateTime("LAST_REAL_UTC_DATE", DateTime.MinValue);
		}
		set
		{
			CustomPlayerPrefs.SetDateTime("LAST_REAL_UTC_DATE", value);
		}
	}

	private DateTime CheckedDate
	{
		get
		{
			DateTime lastRealUtcTime = LastRealUtcTime;
			DateTime realUtcTime = RealUtcTime;
			if (lastRealUtcTime == DateTime.MinValue)
			{
				return realUtcTime;
			}
			int num = DateTime.Compare(realUtcTime, lastRealUtcTime);
			return (num >= 0) ? realUtcTime : lastRealUtcTime;
		}
	}

	public float DiamondCoinsMultiplier
	{
		get
		{
			return (!IsSubscriptionActive) ? 1f : diamondCoinsMultiplier;
		}
	}

	public float DiamondOfflineRewardMultiplier
	{
		get
		{
			return (!IsSubscriptionActive) ? 1f : diamondOfflineRewardMultiplier;
		}
	}

	public bool IsSubscriptionActive
	{
		get
		{
			SubscriptionResult subscriptionResult = SubscriptionForDate(CheckedDate);
			bool result = !string.IsNullOrEmpty(subscriptionResult.productID) || IsLastSubscriptionActive;
			IsLastSubscriptionActive = !string.IsNullOrEmpty(subscriptionResult.productID);
			return result;
		}
	}

	public bool IsLastSubscriptionActive
	{
		get
		{
			return CustomPlayerPrefs.GetBool("is_last_subscription_active", false);
		}
		set
		{
			if (!isLastSubscritionChangingAvailable)
			{
				CustomPlayerPrefs.SetBool("is_last_subscription_active", value);
			}
		}
	}

	public string ActiveSubscription
	{
		get
		{
			SubscriptionResult subscriptionResult = SubscriptionForDate(DateTime.Now);
			string result = subscriptionResult.productID;
			ShopItemSubscription shopItemSubscription = CachedShopManager.ShopItemByType(ShopItemType.SubscriptionWeekly) as ShopItemSubscription;
			ShopItemSubscription shopItemSubscription2 = CachedShopManager.ShopItemByType(ShopItemType.SubscriptionMonthly) as ShopItemSubscription;
			ShopItemSubscription shopItemSubscription3 = CachedShopManager.ShopItemByType(ShopItemType.SubscriptionYearly) as ShopItemSubscription;
			if (shopItemSubscription.ProductID == subscriptionResult.productID)
			{
				result = shopItemSubscription.ShopItemID;
			}
			else if (shopItemSubscription2.ProductID == subscriptionResult.productID)
			{
				result = shopItemSubscription2.ShopItemID;
			}
			else if (shopItemSubscription3.ProductID == subscriptionResult.productID)
			{
				result = shopItemSubscription3.ShopItemID;
			}
			return result;
		}
	}

	public string LastActiveSubscription
	{
		get
		{
			return CustomPlayerPrefs.GetString("last_active_subscription");
		}
		set
		{
			CustomPlayerPrefs.SetString("last_active_subscription", value);
		}
	}

	public bool LastActiveSubscriptionDataSent
	{
		get
		{
			return CustomPlayerPrefs.GetBool("subscription_was_activated");
		}
		set
		{
			CustomPlayerPrefs.SetBool("subscription_was_activated", value);
		}
	}

	public DateTime LastSubscriptionRewardDate
	{
		get
		{
			return CustomPlayerPrefs.GetDateTime("subscription_reward_date", DateTime.MinValue);
		}
		set
		{
			CustomPlayerPrefs.SetDateTime("subscription_reward_date", value);
		}
	}

	public DateTime NextSubscriptionRewardDate
	{
		get
		{
			return LastSubscriptionRewardDate.AddDays(1.0);
		}
	}

	public int SubscriptionRewardCount
	{
		get
		{
			DateTime lastSubscriptionRewardDate = LastSubscriptionRewardDate;
			TimeSpan timeSpan = default(TimeSpan);
			if (lastSubscriptionRewardDate != DateTime.MinValue)
			{
				SubscriptionResult subscriptionResult = SubscriptionForDate(lastSubscriptionRewardDate);
				SubscriptionResult subscriptionResult2 = SubscriptionForDate(CheckedDate);
				if (subscriptionResult.subscriptionID == subscriptionResult2.subscriptionID)
				{
					timeSpan = CheckedDate - lastSubscriptionRewardDate;
				}
				else
				{
					TimeSpan timeSpan2 = subscriptionResult.expirationDate - lastSubscriptionRewardDate;
					TimeSpan timeSpan3 = CheckedDate - subscriptionResult2.purchaseDate;
					timeSpan = timeSpan2 + timeSpan3;
				}
			}
			else
			{
				SubscriptionResult subscriptionResult3 = LastSubscription();
				if (!string.IsNullOrEmpty(subscriptionResult3.productID))
				{
					LastSubscriptionRewardDate = subscriptionResult3.purchaseDate;
					timeSpan = CheckedDate - subscriptionResult3.purchaseDate;
					int num = ((!CachedShopManager.IsPurchasesInSandbox) ? timeSpan.Days : (timeSpan.Minutes / 2));
					return num + 1;
				}
			}
			return (!CachedShopManager.IsPurchasesInSandbox) ? timeSpan.Days : (timeSpan.Minutes / 2);
		}
	}

	public string PrivacyPolicyLink
	{
		get
		{
			return privacyPolicyLink;
		}
	}

	public string PrivacyPolicyTitle
	{
		get
		{
			return privacyPolicyTitle;
		}
	}

	public string SubscriptionLink
	{
		get
		{
			return subscriptionLinkAndroid;
		}
	}

	public string SubscriptionTitle
	{
		get
		{
			return subscriptionTitle;
		}
	}

	public string TermsOfUseLink
	{
		get
		{
			return termsOfUseLink;
		}
	}

	public string TermsOfUseTitle
	{
		get
		{
			return termsOfUseTitle;
		}
	}

	private ShopManager CachedShopManager
	{
		get
		{
			if (cachedShopManager == null)
			{
				cachedShopManager = SingletonMonoBehaviour<ShopManager>.Instance;
			}
			return cachedShopManager;
		}
	}

	private bool IsFakeSubscriptionActive
	{
		get
		{
			return isFakeSubscriptionActive;
		}
		set
		{
			if (isFakeSubscriptionActive != value)
			{
				isFakeSubscriptionActive = value;
				if (SubscriptionManager.OnFakeSubscriptionActivated != null)
				{
					SubscriptionManager.OnFakeSubscriptionActivated();
				}
			}
		}
	}

	public static event Action OnFakeSubscriptionActivated;

	private void Start()
	{
		string activeSubscription = ActiveSubscription;
		if (LastActiveSubscription != activeSubscription)
		{
			LastActiveSubscription = activeSubscription;
		}
		if (string.IsNullOrEmpty(activeSubscription))
		{
			activeSubscription = "simple";
		}
	}

	private void OnEnable()
	{
		CustomGUI.OnDebugGUI += CustomGUI_OnDebugGUI;
	}

	private void OnDisable()
	{
		CustomGUI.OnDebugGUI -= CustomGUI_OnDebugGUI;
	}

	private void Update()
	{
		checkSubscriptionTimer += Time.deltaTime;
		if (checkSubscriptionTimer >= 180f)
		{
			UpdateSubscriptionUserProperty();
			checkSubscriptionTimer = 0f;
		}
		if (isLastSubscritionChangingAvailable)
		{
			startSubscriptionTimer += Time.deltaTime;
			if (startSubscriptionTimer >= 0.2f)
			{
				startSubscriptionTimer = 0f;
			}
			else
			{
				isLastSubscritionChangingAvailable = false;
			}
		}
	}

	public void ClaimReward()
	{
		SubscriptionResult subscriptionResult = SubscriptionForDate(CheckedDate);
		TimeSpan timeSpan = CheckedDate - LastSubscriptionRewardDate;
		if (!string.IsNullOrEmpty(subscriptionResult.productID))
		{
			if (CachedShopManager.IsPurchasesInSandbox)
			{
				int num = timeSpan.Minutes / 2;
				LastSubscriptionRewardDate = LastSubscriptionRewardDate.AddMinutes((float)num * 2f);
			}
			else
			{
				int days = timeSpan.Days;
				LastSubscriptionRewardDate = LastSubscriptionRewardDate.AddDays(days);
			}
		}
		else
		{
			LastSubscriptionRewardDate = CheckedDate;
		}
	}

	private void UpdateSubscriptionUserProperty()
	{
		if (LastActiveSubscription != ActiveSubscription)
		{
			string activeSubscription = ActiveSubscription;
			LastActiveSubscription = ActiveSubscription;
			if (string.IsNullOrEmpty(activeSubscription))
			{
				activeSubscription = "simple";
			}
		}
	}

	private SubscriptionResult SubscriptionForDate(DateTime date)
	{
		SubscriptionResult subscriptionResult = default(SubscriptionResult);
		return LLStoreManager.SubscriptionForDate(date);
	}

	private SubscriptionResult SubscriptionForID(string subscriptionID)
	{
		SubscriptionResult subscriptionResult = default(SubscriptionResult);
		return LLStoreManager.SubscriptionForID(subscriptionID);
	}

	private SubscriptionResult LastSubscription()
	{
		SubscriptionResult subscriptionResult = default(SubscriptionResult);
		return LLStoreManager.LastSubscription();
	}

	private void CustomGUI_OnDebugGUI()
	{
		if (GUI.Button(new Rect(300f, 300f, 200f, 200f), "Subscription On"))
		{
			IsFakeSubscriptionActive = true;
		}
		if (GUI.Button(new Rect(500f, 300f, 200f, 200f), "Subscription Off"))
		{
			IsFakeSubscriptionActive = false;
		}
	}
}
