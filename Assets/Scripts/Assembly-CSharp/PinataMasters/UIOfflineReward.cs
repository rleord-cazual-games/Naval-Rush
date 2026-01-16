using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UIOfflineReward : UITweensUnit<UnitResult>
	{
		[SerializeField]
		private TweenImageColor tweenColor;

		[Header("Content")]
		[SerializeField]
		private Button buttonCollect;

		[SerializeField]
		private Text textButtonCollect;

		[SerializeField]
		private Button buttonCollectX6;

		[SerializeField]
		private Text textButtonCollectx6;

		private uint coins;

		protected override void Awake()
		{
			base.Awake();
			buttonCollect.onClick.AddListener(Collect);
			buttonCollectX6.onClick.AddListener(CollectX6);
			IronSource.OnVideoViewed += GetReward;
		}

		private void OnDestroy()
		{
			IronSource.OnVideoViewed -= GetReward;
		}

		public void Show(uint coins, Action onHided)
		{
			this.coins = coins;
			textButtonCollect.text = coins.ToShortFormat();
			textButtonCollectx6.text = (coins * 2).ToShortFormat();
			buttonCollect.gameObject.SetActive(!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive);
			Show(delegate
			{
				onHided();
			});
		}

		public override void Show(Action<UnitResult> onHided = null)
		{
			base.Show(onHided);
			tweenColor.Duration = durationShow;
			tweenColor.Play();
		}

		public override void Hide(UnitResult result = null)
		{
			base.Hide(result);
			tweenColor.Duration = durationHide;
			tweenColor.Play(null, false);
		}

		private void GetReward(bool isViewed)
		{
			if (!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
			{
				IronSource.ShowBanner();
			}
			if (isViewed)
			{
				Player.AddCoins(OfflineReward.TakeOfflineReward() * 2);
				Hide();
			}
		}

		private void Collect()
		{
			Player.AddCoins(OfflineReward.TakeOfflineReward());
			Hide();
		}

		private void CollectX6()
		{
			if (SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
			{
				Player.AddCoins(OfflineReward.TakeOfflineReward() * 2);
				Hide();
			}
			else
			{
				IronSource.HideBanner();
				IronSource.ShowVideo();
			}
		}
	}
}
