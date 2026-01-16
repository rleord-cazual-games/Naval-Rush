using UnityEngine;

[CreateAssetMenu(fileName = "LLPromoFetchSettings")]
public class LLPromoFetchSettings : ScriptableSingleton<LLPromoFetchSettings>
{
	private const string DEVELOPMENT_SERVER_URI = "https://game-service-dev.playgendary.com/api/v3/config/";

	private const string PRODUCTION_SERVER_URI = "https://game-service.playgendary.com/api/v3/config/";

	private const string DEPENDENCIES_GRADLE_ELEMENTS = "compile 'com.google.code.gson:gson:2.8.2'";

	[Header("AuthorizationToken")]
	public string authToken = string.Empty;

	[Header("Android Settings")]
	public AndroidBuildSettings androidSettings;

	public static string ServerUri
	{
		get
		{
			return (!IsDebugBuild) ? "https://game-service.playgendary.com/api/v3/config/" : "https://game-service-dev.playgendary.com/api/v3/config/";
		}
	}

	public static string AuthorizationToken
	{
		get
		{
			return ScriptableSingleton<LLPromoFetchSettings>.Instance.authToken;
		}
	}

	public static AndroidBuildSettings AndroidSettings
	{
		get
		{
			return ScriptableSingleton<LLPromoFetchSettings>.Instance.androidSettings;
		}
		set
		{
			ScriptableSingleton<LLPromoFetchSettings>.Instance.androidSettings = value;
		}
	}

	public static string[] DependenciesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("compile 'com.google.code.gson:gson:2.8.2'");
		}
	}

	public static bool IsDebugBuild
	{
		get
		{
			bool result = true;
			if (!Debug.isDebugBuild)
			{
				result = false;
			}
			return result;
		}
	}
}
