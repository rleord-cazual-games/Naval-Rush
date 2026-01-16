using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UISubscriptionFoolish : UISubscriptionPopup
	{
		private string SUBSCRIPTION_PANEL_DESC;

		private const string SUBSCRIPTION_LABEL_DESC = "3 days free, then {0} per week";

		private const string SUBSCRIPTION_WEEKLY_DEFAULT_PRICE = "$7.99";

		[SerializeField]
		private TweenScale tweenScale;

		[SerializeField]
		private TweenImageColor tweenColor;

		[SerializeField]
		private Button startButton;

		[SerializeField]
		private Button weekButton;

		[SerializeField]
		private Text priceLabel;

		[SerializeField]
		private Text pricePanel;

		private ShopItemSubscription subscriptionWeekItem;

		public bool IsPopUpAvailabe
		{
			get
			{
				return !SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive && Application.internetReachability != NetworkReachability.NotReachable;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			SUBSCRIPTION_PANEL_DESC = pricePanel.text;
			GetComponent<Canvas>().worldCamera = Camera.main;
			subscriptionWeekItem = SingletonMonoBehaviour<ShopManager>.Instance.ShopItemByType(ShopItemType.SubscriptionWeekly) as ShopItemSubscription;
			startButton.onClick.AddListener(BuyFoolishSubscription);
			weekButton.onClick.AddListener(BuyFoolishSubscription);
			if (subscriptionWeekItem != null)
			{
				subscriptionWeekItem.OnPriceChanged += ShopItem_OnPriceChanged;
			}
			SetPrice();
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
				weekButton.gameObject.SetActive(!subscriptionWeekItem.IsTrial);
				startButton.gameObject.SetActive(subscriptionWeekItem.IsTrial);
				string priceString = subscriptionWeekItem.PriceString;
				string arg = ((!string.IsNullOrEmpty(priceString)) ? priceString : "$7.99");
				priceLabel.text = string.Format("3 days free, then {0} per week", arg);
				pricePanel.text = string.Format(SUBSCRIPTION_PANEL_DESC, arg);
			}
		}

		private void BuyFoolishSubscription()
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
			startButton.interactable = true;
		}

		protected override void DisableInput()
		{
			base.DisableInput();
			startButton.interactable = false;
		}
	}
}
