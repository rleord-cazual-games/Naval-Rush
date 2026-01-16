using UnityEngine;

[CreateAssetMenu(fileName = "LLAppsflyerSettings")]
public class LLAppsflyerSettings : ScriptableSingleton<LLAppsflyerSettings>
{
	private const string DEPENDENCIES_GRADLE_ELEMENTS = "compile 'com.appsflyer:af-android-sdk:4.8.15@aar'\tcompile 'com.android.installreferrer:installreferrer:1.0'";

	[Header("App ID")]
	public string appID = string.Empty;

	[Header("Dev Key")]
	public string devKey = string.Empty;

	[Header("Debug")]
	public bool enableDebug;

	[Header("Android")]
	public AndroidBuildSettings androidSettings;

	public static AndroidBuildSettings AndroidSettings
	{
		get
		{
			return ScriptableSingleton<LLAppsflyerSettings>.Instance.androidSettings;
		}
		set
		{
			ScriptableSingleton<LLAppsflyerSettings>.Instance.androidSettings = value;
		}
	}

	public static string[] DependenciesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("compile 'com.appsflyer:af-android-sdk:4.8.15@aar'\tcompile 'com.android.installreferrer:installreferrer:1.0'");
		}
	}

	public static string AppID()
	{
		return ScriptableSingleton<LLAppsflyerSettings>.Instance.appID;
	}

	public static string DevKey()
	{
		return ScriptableSingleton<LLAppsflyerSettings>.Instance.devKey;
	}

	public static bool EnableDebug()
	{
		return ScriptableSingleton<LLAppsflyerSettings>.Instance.enableDebug;
	}
}
