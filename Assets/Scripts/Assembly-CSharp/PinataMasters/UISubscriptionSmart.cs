using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UISubscriptionSmart : UISubscriptionPopup
	{
		private string SUBSCRIPTION_PANEL_DESC;

		private const string WEEK_PRICE_DESC = "1 WEEK    {0}";

		private const string MONTH_PRICE_DESC = "1 MONTH    {0}";

		private const string YEAR_PRICE_DESC = "1 YEAR    {0}";

		private const string TRIAL_PRICE_DESC = "3 days free, then {0} per week";

		private const string SUBSCRIPTION_WEEKLY_DEFAULT_PRICE = "7.99 $";

		private const string SUBSCRIPTION_MONTHLY_DEFAULT_PRICE = "19.99 $";

		private const string SUBSCRIPTION_YEARLY_DEFAULT_PRICE = "99.99 $";

		[SerializeField]
		private TweenScale tweenScale;

		[SerializeField]
		private TweenImageColor tweenColor;

		[SerializeField]
		private Text panelText;

		[SerializeField]
		private Button trialButton;

		[SerializeField]
		private Text trialPriceLabel;

		[SerializeField]
		private Button weekButton;

		[SerializeField]
		private Text weekPriceLabel;

		[SerializeField]
		private Button monthButton;

		[SerializeField]
		private Text monthPriceLabel;

		[SerializeField]
		private Button yearButton;

		[SerializeField]
		private Text yearPriceLabel;

		private ShopItemSubscription subscriptionWeekItem;

		private ShopItemSubscription subscriptionMonthItem;

		private ShopItemSubscription subscriptionYearItem;

		protected override void Awake()
		{
			base.Awake();
			SUBSCRIPTION_PANEL_DESC = panelText.text;
			subscriptionWeekItem = SingletonMonoBehaviour<ShopManager>.Instance.ShopItemByType(ShopItemType.SubscriptionWeekly) as ShopItemSubscription;
			subscriptionMonthItem = SingletonMonoBehaviour<ShopManager>.Instance.ShopItemByType(ShopItemType.SubscriptionMonthly) as ShopItemSubscription;
			subscriptionYearItem = SingletonMonoBehaviour<ShopManager>.Instance.ShopItemByType(ShopItemType.SubscriptionYearly) as ShopItemSubscription;
			if (subscriptionWeekItem != null)
			{
				subscriptionWeekItem.OnPriceChanged += ShopItem_OnPriceChanged;
			}
			if (subscriptionMonthItem != null)
			{
				subscriptionMonthItem.OnPriceChanged += ShopItem_OnPriceChanged;
			}
			if (subscriptionYearItem != null)
			{
				subscriptionYearItem.OnPriceChanged += ShopItem_OnPriceChanged;
			}
			trialButton.onClick.AddListener(BuyWeekSubscription);
			weekButton.onClick.AddListener(BuyWeekSubscription);
			monthButton.onClick.AddListener(BuyMonthSubscription);
			yearButton.onClick.AddListener(BuyYearSubscription);
			SetPrice();
		}

		private void OnDestroy()
		{
			if (subscriptionWeekItem != null)
			{
				subscriptionWeekItem.OnPriceChanged -= ShopItem_OnPriceChanged;
			}
			if (subscriptionMonthItem != null)
			{
				subscriptionMonthItem.OnPriceChanged -= ShopItem_OnPriceChanged;
			}
			if (subscriptionYearItem != null)
			{
				subscriptionYearItem.OnPriceChanged -= ShopItem_OnPriceChanged;
			}
		}

		public override void Show(Action<UnitResult> onHided = null)
		{
			base.Show(onHided);
			tweenColor.Duration = 0.6f;
			tweenColor.Play();
			if (tweenScale != null)
			{
				tweenScale.ResetTween();
				tweenScale.Play(true);
			}
		}

		private void ShopItem_OnPriceChanged(ShopItem shopItem)
		{
			SetPrice();
		}

		private void SetPrice()
		{
			if (subscriptionWeekItem != null)
			{
				string priceString = subscriptionWeekItem.PriceString;
				string arg = ((!string.IsNullOrEmpty(priceString)) ? priceString : "7.99 $");
				trialButton.gameObject.SetActive(subscriptionWeekItem.IsTrial);
				weekButton.gameObject.SetActive(!subscriptionWeekItem.IsTrial);
				if (!subscriptionWeekItem.IsTrial)
				{
					panelText.text = string.Format(SUBSCRIPTION_PANEL_DESC, arg);
					weekPriceLabel.text = string.Format("1 WEEK    {0}", arg);
				}
				else
				{
					panelText.text = string.Format(SUBSCRIPTION_PANEL_DESC, arg);
					trialPriceLabel.text = string.Format("3 days free, then {0} per week", arg);
				}
			}
			if (subscriptionMonthItem != null)
			{
				string priceString2 = subscriptionMonthItem.PriceString;
				string arg2 = ((!string.IsNullOrEmpty(priceString2)) ? priceString2 : "19.99 $");
				monthPriceLabel.text = string.Format("1 MONTH    {0}", arg2);
			}
			if (subscriptionYearItem != null)
			{
				string priceString3 = subscriptionYearItem.PriceString;
				string arg3 = ((!string.IsNullOrEmpty(priceString3)) ? priceString3 : "99.99 $");
				yearPriceLabel.text = string.Format("1 YEAR    {0}", arg3);
			}
		}

		private void BuyWeekSubscription()
		{
			if (!(subscriptionWeekItem != null) || subscriptionWeekItem.Bought)
			{
				return;
			}
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				UINoInternet.Show();
				return;
			}
			subscriptionWeekItem.OnItemPurchased += ShopItem_OnItemPurchased;
			subscriptionWeekItem.OnItemPurchaseFailed += ShopItem_OnItemPurchaseFailed;
			DisableInput();
			bool flag = false;
			if (subscriptionWeekItem.IsDataReceived)
			{
				flag = subscriptionWeekItem.TryBuy();
			}
			if (!flag)
			{
				UnHandleSubscriptionEvents();
			}
		}

		private void BuyMonthSubscription()
		{
			if (!(subscriptionMonthItem != null) || subscriptionMonthItem.Bought)
			{
				return;
			}
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				UINoInternet.Show();
				return;
			}
			subscriptionMonthItem.OnItemPurchased += ShopItem_OnItemPurchased;
			subscriptionMonthItem.OnItemPurchaseFailed += ShopItem_OnItemPurchaseFailed;
			DisableInput();
			bool flag = false;
			if (subscriptionMonthItem.IsDataReceived)
			{
				flag = subscriptionMonthItem.TryBuy();
			}
			if (!flag)
			{
				UnHandleSubscriptionEvents();
			}
		}

		private void BuyYearSubscription()
		{
			if (!(subscriptionYearItem != null) || subscriptionYearItem.Bought)
			{
				return;
			}
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				UINoInternet.Show();
				return;
			}
			subscriptionYearItem.OnItemPurchased += ShopItem_OnItemPurchased;
			subscriptionYearItem.OnItemPurchaseFailed += ShopItem_OnItemPurchaseFailed;
			DisableInput();
			bool flag = false;
			if (subscriptionYearItem.IsDataReceived)
			{
				flag = subscriptionYearItem.TryBuy();
			}
			if (!flag)
			{
				UnHandleSubscriptionEvents();
			}
		}

		private void ShopItem_OnItemPurchased(ShopItem shopItem)
		{
			UnHandleSubscriptionEvents();
			Hide();
		}

		private void ShopItem_OnItemPurchaseFailed(ShopItem shopItem)
		{
			UnHandleSubscriptionEvents();
		}

		private void UnHandleSubscriptionEvents()
		{
			subscriptionWeekItem.OnItemPurchased -= ShopItem_OnItemPurchased;
			subscriptionWeekItem.OnItemPurchaseFailed -= ShopItem_OnItemPurchaseFailed;
			EnableInput();
		}

		protected override void EnableInput()
		{
			base.EnableInput();
			weekButton.interactable = true;
			monthButton.interactable = true;
			yearButton.interactable = true;
		}

		protected override void DisableInput()
		{
			base.DisableInput();
			weekButton.interactable = false;
			monthButton.interactable = false;
			yearButton.interactable = false;
		}
	}
}
