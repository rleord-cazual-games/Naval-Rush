using System;
using AOT;
using UnityEngine;

public sealed class LLIronSourceManager
{
	private delegate void LLIronSourceNativeDelegate();

	private delegate void LLIronSourceNativeDelegateStatus(bool result);

	private delegate void LLIronSourceNativeDelegateCredits(int totalCredits, bool isFirstCreditsCheck);

	public const string CURRENT_RECEIVED_CREDITS = "current_received_credits";

	private const string VIDEO_CALLBACKS_WRONG_ORDER = "video_callbacks_wrong_order";

	private const string METHOD_INIT = "LLIronSourceInit";

	private const string METHOD_SET_USER_CONSENT = "LLIronSourceSetUserConsent";

	private const string METHOD_SET_INTERSTITIAL_CALLBACKS = "LLIronSourceSetInterstitialCallbacks";

	private const string METHOD_SET_VIDEO_CALLBACKS = "LLIronSourceSetVideoCallbacks";

	private const string METHOD_IS_VIDEO_AVAILABLE = "LLIronSourceIsVideoAvailable";

	private const string METHOD_IS_INTERSTITIAL_AVAILABLE = "LLIronSourceIsInterstitialAvailable";

	private const string METHOD_SET_BANNER_CALLBACKS = "LLIronSourceSetBannerCallbacks";

	private const string METHOD_IS_BANNER_AVAILABLE = "LLIronSourceIsBannerAvailable";

	private const string METHOD_LOAD_BANNER = "LLIronSourceLoadBanner";

	private const string METHOD_SHOW_BANNER = "LLIronSourceShowBanner";

	private const string METHOD_HIDE_BANNER = "LLIronSourceHideBanner";

	private const string METHOD_SHOW_VIDEO_AD = "LLIronSourceShowVideoAd";

	private const string METHOD_SHOW_INTERSTITIAL = "LLIronSourceShowInterstitial";

	private const string METHOD_FETCH_INTERSTITIAL = "LLIronSourceFetchInterstitial";

	private const string METHOD_GET_VERSION = "LLIronSourceGetVersion";

	private const string METHOD_VALIDATE_INTEGRATION = "LLIronSourceValidateIntegration";

	private const string METHOD_SET_OFFERWALL_CALLBACKS = "LLIronSourceSetOfferwallCallbacks";

	private const string METHOD_SHOW_OFFERWALL = "LLIronSourceShowOfferwall";

	private const string METHOD_RECEIVE_CREDITS = "LLIronSourceReceiveCredits";

	private static bool isConsentSpecified;

	public static bool IsVideoAvailable
	{
		get
		{
			bool flag = true;
			return LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic<bool>("LLIronSourceIsVideoAvailable", Array.Empty<object>());
		}
	}

	public static bool IsInterstitialAvailable
	{
		get
		{
			bool flag = true;
			return LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic<bool>("LLIronSourceIsInterstitialAvailable", Array.Empty<object>());
		}
	}

	public static bool IsOfferwallAvailable
	{
		get
		{
			return true;
		}
	}

	public static bool IsBannerAvailable
	{
		get
		{
			bool flag = false;
			return LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic<bool>("LLIronSourceIsBannerAvailable", Array.Empty<object>());
		}
	}

	public static int CurrentReceivedCredits
	{
		get
		{
			return PlayerPrefs.GetInt("current_received_credits", 0);
		}
		set
		{
			PlayerPrefs.SetInt("current_received_credits", value);
		}
	}

	public static event Action<bool> OnIronSourceVideoShow;

	public static event Action<bool> OnIronSourceVideoFinish;

	public static event Action OnIronSourceVideoClicked;

	public static event Action<bool> OnIronSourceInterstitialShow;

	public static event Action OnIronSourceInterstitialFinish;

	public static event Action OnIronSourceInterstitialClicked;

	public static event Action OnIronSourceInterstitialLoaded;

	public static event Action<bool> OnIronSourceBannerDidLoad;

	public static event Action OnIronSourceBannerClick;

	public static event Action<bool> OnIronSourceOfferwallShow;

	public static event Action<int> OnIronSourceOfferwallCreditsReceived;

	public static event Action<bool> OnIronSourceOfferwallInitialized;

	public static void SetUserConsent(bool isConsentAvailable)
	{
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceSetUserConsent", isConsentAvailable);
		isConsentSpecified = true;
	}

	public static void Initialize()
	{
		if (!isConsentSpecified)
		{
			Debug.LogError("You should call SetUserConsent method before Initialize!");
			Application.Quit();
			return;
		}
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceSetInterstitialCallbacks", LLAndroidJavaCallback.ProxyCallback(InterstitialDidPresent), LLAndroidJavaCallback.ProxyCallback(InterstitialDidDismiss), LLAndroidJavaCallback.ProxyCallback(InterstitialClicked), LLAndroidJavaCallback.ProxyCallback(InterstitialLoaded));
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceSetVideoCallbacks", LLAndroidJavaCallback.ProxyCallback(VideoDidPresent), LLAndroidJavaCallback.ProxyCallback(VideoClicked), LLAndroidJavaCallback.ProxyCallback(VideoDidDismiss, 0.05f));
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceSetOfferwallCallbacks", LLAndroidJavaCallback.ProxyCallback(OfferwallIsInitialized), LLAndroidJavaCallback.ProxyCallback(OfferwallCreditsReceived), LLAndroidJavaCallback.ProxyCallback(OfferwallDidPresent));
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceSetBannerCallbacks", LLAndroidJavaCallback.ProxyCallback(BannerDidLoad), LLAndroidJavaCallback.ProxyCallback(OnBannerClickCallback));
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceInit", LLIronSourceSettings.AppKey);
		if ((LLIronSourceSettings.Modules & IronSourceModule.Banner) != 0)
		{
			LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceLoadBanner", (int)LLIronSourceSettings.BannerSettings.sizeType, (int)LLIronSourceSettings.BannerSettings.customBannerSize.x, (int)LLIronSourceSettings.BannerSettings.customBannerSize.y, (int)LLIronSourceSettings.BannerSettings.position);
		}
		if (LLIronSourceSettings.ValidateIntegration)
		{
			LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceValidateIntegration");
		}
	}

	public static void ShowVideo()
	{
		if (LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic<bool>("LLIronSourceIsVideoAvailable", Array.Empty<object>()))
		{
			LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceShowVideoAd");
		}
	}

	public static void ShowInterstitial()
	{
		if (LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic<bool>("LLIronSourceIsInterstitialAvailable", Array.Empty<object>()))
		{
			LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceShowInterstitial");
		}
	}

	public static void ShowBanner()
	{
		if (IsBannerAvailable)
		{
			LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceShowBanner");
		}
	}

	public static void HideBanner()
	{
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceHideBanner");
	}

	public static void ShowOfferwall()
	{
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceShowOfferwall");
	}

	public static string GetVersion()
	{
		string empty = string.Empty;
		return LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic<string>("LLIronSourceGetVersion", Array.Empty<object>());
	}

	public static void RequestInterstitial()
	{
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceFetchInterstitial");
	}

	public static void ReceiveCredits()
	{
		LLAndroidJavaSingletone<LLIronSourceManager>.CallStatic("LLIronSourceReceiveCredits");
	}

	public static void SaveCredits(int amount)
	{
		CurrentReceivedCredits = amount;
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegateStatus))]
	private static void InterstitialDidPresent(bool result)
	{
		if (LLIronSourceManager.OnIronSourceInterstitialShow != null)
		{
			LLIronSourceManager.OnIronSourceInterstitialShow(result);
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegate))]
	private static void InterstitialDidDismiss()
	{
		if (LLIronSourceManager.OnIronSourceInterstitialFinish != null)
		{
			LLIronSourceManager.OnIronSourceInterstitialFinish();
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegate))]
	private static void InterstitialClicked()
	{
		if (LLIronSourceManager.OnIronSourceInterstitialClicked != null)
		{
			LLIronSourceManager.OnIronSourceInterstitialClicked();
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegate))]
	private static void InterstitialLoaded()
	{
		if (LLIronSourceManager.OnIronSourceInterstitialLoaded != null)
		{
			LLIronSourceManager.OnIronSourceInterstitialLoaded();
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegateStatus))]
	private static void VideoDidDismiss(bool result)
	{
		if (LLIronSourceManager.OnIronSourceVideoFinish != null)
		{
			LLIronSourceManager.OnIronSourceVideoFinish(result);
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegateStatus))]
	private static void VideoDidPresent(bool result)
	{
		if (LLIronSourceManager.OnIronSourceVideoShow != null)
		{
			LLIronSourceManager.OnIronSourceVideoShow(result);
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegateStatus))]
	private static void VideoClicked()
	{
		if (LLIronSourceManager.OnIronSourceVideoClicked != null)
		{
			LLIronSourceManager.OnIronSourceVideoClicked();
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegate))]
	private static void VideoCallbacksWrongOrder()
	{
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegateStatus))]
	private static void BannerDidLoad(bool result)
	{
		if (LLIronSourceManager.OnIronSourceBannerDidLoad != null)
		{
			LLIronSourceManager.OnIronSourceBannerDidLoad(result);
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegate))]
	private static void OnBannerClickCallback()
	{
		if (LLIronSourceManager.OnIronSourceBannerClick != null)
		{
			LLIronSourceManager.OnIronSourceBannerClick();
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegateStatus))]
	private static void OfferwallDidPresent(bool result)
	{
		if (LLIronSourceManager.OnIronSourceOfferwallShow != null)
		{
			LLIronSourceManager.OnIronSourceOfferwallShow(result);
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegateCredits))]
	private static void OfferwallCreditsReceived(int totalCredits, bool isFirstCreditsCheck)
	{
		if (isFirstCreditsCheck)
		{
			CurrentReceivedCredits = totalCredits;
			return;
		}
		int obj = totalCredits - CurrentReceivedCredits;
		if (LLIronSourceManager.OnIronSourceOfferwallCreditsReceived != null)
		{
			LLIronSourceManager.OnIronSourceOfferwallCreditsReceived(obj);
		}
	}

	[MonoPInvokeCallback(typeof(LLIronSourceNativeDelegateStatus))]
	private static void OfferwallIsInitialized(bool result)
	{
		if (LLIronSourceManager.OnIronSourceOfferwallInitialized != null)
		{
			LLIronSourceManager.OnIronSourceOfferwallInitialized(result);
		}
	}
}
