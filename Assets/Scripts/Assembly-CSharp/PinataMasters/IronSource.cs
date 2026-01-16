using System;
using UnityEngine;

namespace PinataMasters
{
	public static class IronSource
	{
		private static UINoADS noADSPopUp;

		private static bool isBannerLoaded;

		private static bool isNeedShowBannerAfterLoad;

		public static bool IsBannerShowing { get; set; }

		public static event Action OnBannerShow;

		public static event Action OnBannerHide;

		public static event Action<bool> OnVideoViewed;

		public static void Init(UINoADS popUp)
		{
			noADSPopUp = popUp;
			LLIronSourceManager.SetUserConsent(true);
			LLIronSourceManager.Initialize();
			LLIronSourceManager.OnIronSourceVideoShow += OnVideoShow;
			LLIronSourceManager.OnIronSourceVideoFinish += OnVideoFinish;
			LLIronSourceManager.OnIronSourceInterstitialShow += OnInterstitialShow;
			LLIronSourceManager.OnIronSourceInterstitialFinish += OnInterstitialFinish;
			LLIronSourceManager.OnIronSourceBannerDidLoad += OnBannerLoad;
		}

		public static void ShowVideo()
		{
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				UINoInternet.Show();
			}
			else if (LLIronSourceManager.IsVideoAvailable)
			{
				LLIronSourceManager.ShowVideo();
			}
			else
			{
				noADSPopUp.Show();
			}
		}

		public static void ShowInterstitial()
		{
			if (LLIronSourceManager.IsInterstitialAvailable)
			{
				LLIronSourceManager.ShowInterstitial();
			}
			else
			{
				LLIronSourceManager.RequestInterstitial();
			}
		}

		public static void ShowBanner()
		{
			if (isBannerLoaded)
			{
				if (LLIronSourceManager.IsBannerAvailable)
				{
					LLAppsflyerManager.LogEvent("ironsource_banner_show");
				}
				LLIronSourceManager.ShowBanner();
				IsBannerShowing = true;
				IronSource.OnBannerShow();
			}
			else
			{
				isNeedShowBannerAfterLoad = true;
			}
		}

		public static void HideBanner()
		{
			LLIronSourceManager.HideBanner();
			IsBannerShowing = false;
			IronSource.OnBannerHide();
			isNeedShowBannerAfterLoad = false;
		}

		private static void OnBannerLoad(bool result)
		{
			Debug.Log("##### OnBannerLoad " + result);
			isBannerLoaded = result;
			if (isNeedShowBannerAfterLoad)
			{
				isNeedShowBannerAfterLoad = false;
				if (!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
				{
					ShowBanner();
				}
			}
		}

		private static void OnVideoShow(bool result)
		{
			if (result)
			{
				LLAppsflyerManager.LogEvent("ironsource_video_show");
				LLAppsflyerManager.LogEvent("af_ironsource_show");
			}
			AudioListener.volume = ((!result) ? 1f : 0f);
		}

		private static void OnInterstitialShow(bool result)
		{
			if (result)
			{
				LLAppsflyerManager.LogEvent("ironsource_interstitial_show");
				LLAppsflyerManager.LogEvent("af_ironsource_show");
			}
			AudioListener.volume = ((!result) ? 1f : 0f);
		}

		private static void OnVideoFinish(bool result)
		{
			IronSource.OnVideoViewed(result);
			AudioListener.volume = 1f;
		}

		private static void OnInterstitialFinish()
		{
			AudioListener.volume = 1f;
		}

		static IronSource()
		{
			IronSource.OnBannerShow = delegate
			{
			};
			IronSource.OnBannerHide = delegate
			{
			};
			IronSource.OnVideoViewed = delegate
			{
			};
			isBannerLoaded = false;
			isNeedShowBannerAfterLoad = false;
		}
	}
}
