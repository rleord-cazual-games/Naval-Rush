using System.Runtime.InteropServices;
using UnityEngine;

[CreateAssetMenu(fileName = "LLIronSourceSettings")]
public class LLIronSourceSettings : ScriptableSingleton<LLIronSourceSettings>
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct IronSourceAdapters
	{
		public const string ADAPTER_ADMOB = "AdMobAdapter";

		public const string ADAPTER_APPLOVIN = "AppLovinAdapter";

		public const string ADAPTER_CHARTBOOST = "ChartboostAdapter";

		public const string ADAPTER_FACEBOOK = "FacebookAdapter";

		public const string ADAPTER_TAPJOY = "TapjoyAdapter";

		public const string ADAPTER_UNITYADS = "UnityAdsAdapter";

		public const string ADAPTER_VUNGLE = "VungleAdapter";
	}

	private const string DEPENDENCIES_GRADLE_ELEMENTS = "compile 'com.ironsource.sdk:mediationsdk:6.7.12@jar'\tcompile 'com.ironsource.adapters:applovinadapter:4.3.0@jar'\tcompile 'com.ironsource.adapters:admobadapter:4.3.0@jar'\tcompile 'com.ironsource.adapters:chartboostadapter:4.1.6@jar'\tcompile 'com.ironsource.adapters:facebookadapter:4.3.0@jar'\tcompile 'com.ironsource.adapters:tapjoyadapter:4.1.3@jar'\tcompile 'com.ironsource.adapters:unityadsadapter:4.1.2@jar'\tcompile 'com.ironsource.adapters:vungleadapter:4.1.4@jar'\tcompile 'com.google.code.gson:gson:2.8.2'\tcompile 'javax.inject:javax.inject:1'\ncompile 'de.greenrobot:eventbus:2.2.1'\ncompile 'io.reactivex:rxjava:1.2.0'\ncompile 'io.reactivex:rxandroid:1.2.1'\ncompile 'com.squareup.okhttp3:okhttp:3.6.0'\ncompile 'com.squareup.okio:okio:1.11.0'\ncompile 'com.squareup.retrofit2:retrofit:2.2.0'\ncompile 'com.squareup.retrofit2:converter-gson:2.2.0'\ncompile 'com.squareup.retrofit2:adapter-rxjava:2.2.0'\ncompile 'com.google.dagger:dagger:2.7'\ncompile 'com.github.vungle:vungle-android-sdk:6.3.17'\ncompile 'com.android.support:recyclerview-v7:25.3.1'\n";

	private const string REPOSITORIES_GRADLE_ELEMENTS = "maven { url \"https://dl.bintray.com/ironsource-mobile/android-sdk\" }\tmaven { url \"https://dl.bintray.com/ironsource-mobile/android-adapters\" }\tmaven { url \"https://jitpack.io\" }";

	[Header("Key")]
	public string appKey = string.Empty;

	[Header("Validate Integration")]
	public bool checkValidate;

	[Header("Exclude frameworks from project")]
	[Enum(typeof(IronSourceAdapters))]
	public string[] excludeFrameworks;

	[Header("Add IronSource framework to project")]
	public bool linkIronSourceFramework = true;

	[Header("Modules to be loaded")]
	[EnumFlags]
	public IronSourceModule modules = IronSourceModule.RewardedVideo | IronSourceModule.Interstitial;

	[Header("Banner Settings")]
	public bool isNeedUseSafeArea = true;

	public IronSourceBannerSettings bannerSettings;

	[Header("Android settings")]
	public AndroidBuildSettings androidSettings;

	public static string AppKey
	{
		get
		{
			return ScriptableSingleton<LLIronSourceSettings>.Instance.appKey;
		}
	}

	public static string[] ExcludeFrameworks
	{
		get
		{
			return ScriptableSingleton<LLIronSourceSettings>.Instance.excludeFrameworks;
		}
	}

	public static bool ValidateIntegration
	{
		get
		{
			return ScriptableSingleton<LLIronSourceSettings>.Instance.checkValidate;
		}
	}

	public static IronSourceModule Modules
	{
		get
		{
			return ScriptableSingleton<LLIronSourceSettings>.Instance.modules;
		}
	}

	public static IronSourceBannerSettings BannerSettings
	{
		get
		{
			return ScriptableSingleton<LLIronSourceSettings>.Instance.bannerSettings;
		}
	}

	public static bool LinkIronSourceFramework
	{
		get
		{
			return ScriptableSingleton<LLIronSourceSettings>.Instance.linkIronSourceFramework;
		}
	}

	public static bool IsNeedUseSafeArea
	{
		get
		{
			return ScriptableSingleton<LLIronSourceSettings>.Instance.isNeedUseSafeArea;
		}
	}

	public static AndroidBuildSettings AndroidSettings
	{
		get
		{
			return ScriptableSingleton<LLIronSourceSettings>.Instance.androidSettings;
		}
		set
		{
			ScriptableSingleton<LLIronSourceSettings>.Instance.androidSettings = value;
		}
	}

	public static string[] DependenciesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("compile 'com.ironsource.sdk:mediationsdk:6.7.12@jar'\tcompile 'com.ironsource.adapters:applovinadapter:4.3.0@jar'\tcompile 'com.ironsource.adapters:admobadapter:4.3.0@jar'\tcompile 'com.ironsource.adapters:chartboostadapter:4.1.6@jar'\tcompile 'com.ironsource.adapters:facebookadapter:4.3.0@jar'\tcompile 'com.ironsource.adapters:tapjoyadapter:4.1.3@jar'\tcompile 'com.ironsource.adapters:unityadsadapter:4.1.2@jar'\tcompile 'com.ironsource.adapters:vungleadapter:4.1.4@jar'\tcompile 'com.google.code.gson:gson:2.8.2'\tcompile 'javax.inject:javax.inject:1'\ncompile 'de.greenrobot:eventbus:2.2.1'\ncompile 'io.reactivex:rxjava:1.2.0'\ncompile 'io.reactivex:rxandroid:1.2.1'\ncompile 'com.squareup.okhttp3:okhttp:3.6.0'\ncompile 'com.squareup.okio:okio:1.11.0'\ncompile 'com.squareup.retrofit2:retrofit:2.2.0'\ncompile 'com.squareup.retrofit2:converter-gson:2.2.0'\ncompile 'com.squareup.retrofit2:adapter-rxjava:2.2.0'\ncompile 'com.google.dagger:dagger:2.7'\ncompile 'com.github.vungle:vungle-android-sdk:6.3.17'\ncompile 'com.android.support:recyclerview-v7:25.3.1'\n");
		}
	}

	public static string[] RepositoriesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("maven { url \"https://dl.bintray.com/ironsource-mobile/android-sdk\" }\tmaven { url \"https://dl.bintray.com/ironsource-mobile/android-adapters\" }\tmaven { url \"https://jitpack.io\" }");
		}
	}
}
