using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UILevelResult : UITweensUnit<UILevelResult.Result>
	{
		public class Result : UnitResult
		{
			public bool X2;
		}

		[Header("Content")]
		[SerializeField]
		private Button buttonCollect;

		[SerializeField]
		private Button buttonCollectX2;

		[SerializeField]
		private Text textCoins;

		[SerializeField]
		private Text textButtonCollect;

		[SerializeField]
		private Text textButtonCollectX2;

		private bool isSubscriptionActive;

		protected override void Awake()
		{
			base.Awake();
			buttonCollect.onClick.AddListener(Collect);
			buttonCollectX2.onClick.AddListener(CollectX2);
			IronSource.OnVideoViewed += GetReward;
		}

		private void OnDestroy()
		{
			IronSource.OnVideoViewed -= GetReward;
		}

		public void Show(uint coins, Action<Result> onHided)
		{
			textCoins.text = coins.ToShortFormat();
			textButtonCollect.text = coins.ToShortFormat();
			textButtonCollectX2.text = (coins * 2).ToShortFormat();
			isSubscriptionActive = SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive;
			buttonCollect.gameObject.SetActive(!isSubscriptionActive);
			Show(onHided);
		}

		private void GetReward(bool isViewed)
		{
			if (!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
			{
				IronSource.ShowBanner();
			}
			if (isViewed)
			{
				AdvertisingLimiter.LastVideoWatchTime = DateTime.Now;
				Hide(new Result
				{
					X2 = true
				});
			}
		}

		private void Collect()
		{
			if (!isSubscriptionActive && DateTime.Now.Subtract(AdvertisingLimiter.LastVideoWatchTime).TotalSeconds >= (double)AdvertisingLimiter.INTERSTITIAL_AFTER_VIDEO_DELAY && DateTime.Now.Subtract(AdvertisingLimiter.LastInterstitialWatchTime).TotalSeconds >= (double)AdvertisingLimiter.INTERSTITIAL_DELAY)
			{
				IronSource.ShowInterstitial();
				AdvertisingLimiter.LastInterstitialWatchTime = DateTime.Now;
			}
			Hide(new Result
			{
				X2 = false
			});
		}

		private void CollectX2()
		{
			if (isSubscriptionActive)
			{
				Hide(new Result
				{
					X2 = true
				});
			}
			else
			{
				IronSource.HideBanner();
				IronSource.ShowVideo();
			}
		}
	}
}
