using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UIPlayerMenu : UITweensUnit<UnitResult>
	{
		[SerializeField]
		private TweenImageColor tweenColor;

		[Header("Content")]
		[SerializeField]
		private RectTransform topPanel;

		[SerializeField]
		private RectTransform bottomPanel;

		[SerializeField]
		private Button buttonClose;

		[SerializeField]
		private Button buttonSettings;

		[SerializeField]
		private Button buttonSubscription;

		[SerializeField]
		private Text textCoins;

		private Vector2 SaveTopOffset { get; set; }

		private Vector2 SaveTopWithBannerOffset { get; set; }

		public static event Action OnSettingsClick;

		public static event Action OnSubscriptionClick;

		protected override void Awake()
		{
			base.Awake();
			SaveTopOffset = new Vector2(topPanel.anchorMax.x, topPanel.anchorMax.y - SafeOffset.Top);
			SaveTopWithBannerOffset = new Vector2(topPanel.anchorMax.x, topPanel.anchorMax.y - SafeOffset.TopWithBanner);
			topPanel.anchorMax = SaveTopOffset;
			bottomPanel.anchorMin = new Vector2(bottomPanel.anchorMin.x, bottomPanel.anchorMin.y + SafeOffset.Bottom);
			buttonClose.onClick.AddListener(OnClickClose);
			buttonSettings.onClick.AddListener(OnClickSettings);
			buttonSubscription.onClick.AddListener(OnClickSubscription);
			RefreshCoinText();
			Player.OnChangeCoins += RefreshCoinText;
			IronSource.OnBannerShow += SetBannerOffset;
			IronSource.OnBannerHide += SetOffset;
		}

		private void OnDestroy()
		{
			Player.OnChangeCoins -= RefreshCoinText;
			IronSource.OnBannerShow -= SetBannerOffset;
			IronSource.OnBannerHide -= SetOffset;
		}

		public override void Show(Action<UnitResult> onHided = null)
		{
			base.Show(onHided);
			tweenColor.Duration = durationShow;
			tweenColor.Play();
			if (IronSource.IsBannerShowing)
			{
				SetBannerOffset();
			}
		}

		public override void Hide(UnitResult result = null)
		{
			base.Hide(result);
			tweenColor.Duration = durationHide;
			tweenColor.Play(null, false);
		}

		private void OnClickClose()
		{
			Hide();
		}

		private void OnClickSettings()
		{
			UIPlayerMenu.OnSettingsClick();
		}

		private void OnClickSubscription()
		{
			if (!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
			{
				UIPlayerMenu.OnSubscriptionClick();
			}
		}

		private void RefreshCoinText()
		{
			textCoins.text = Player.Coins.ToShortFormat();
		}

		private void SetBannerOffset()
		{
			topPanel.anchorMax = SaveTopWithBannerOffset;
		}

		private void SetOffset()
		{
			topPanel.anchorMax = SaveTopOffset;
		}

		static UIPlayerMenu()
		{
			UIPlayerMenu.OnSubscriptionClick = delegate
			{
			};
		}
	}
}
