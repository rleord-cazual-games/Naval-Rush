using UnityEngine;

[CreateAssetMenu(fileName = "LLFirebaseSettings")]
public class LLFirebaseSettings : ScriptableSingleton<LLFirebaseSettings>
{
	private const string DEPENDENCIES_GRADLE_ELEMENTS = "compile \"com.google.firebase:firebase-core:16.0.3\"\tcompile \"com.google.firebase:firebase-config:16.0.0\"";

	private const string REPOSITORIES_GRADLE_ELEMENTS = "maven { url 'https://maven.google.com' }";

	[Header("App ID")]
	public string appID = string.Empty;

	[Header("GCMSender ID")]
	public string gcmSenderID = string.Empty;

	[Header("Api Key")]
	public string apiKey = string.Empty;

	[Header("Client ID")]
	public string clientID = string.Empty;

	[Header("Cache Expiration")]
	public long cacheExpiration = 3600L;

	[Header("Android build settings")]
	public AndroidBuildSettings androidSettings;

	[Space(10f)]
	[Header("Remote Config Default Values")]
	public DefaultValueStruct[] defaultValues;

	public static AndroidBuildSettings AndroidSettings
	{
		get
		{
			return ScriptableSingleton<LLFirebaseSettings>.Instance.androidSettings;
		}
		set
		{
			ScriptableSingleton<LLFirebaseSettings>.Instance.androidSettings = value;
		}
	}

	public static string[] DependenciesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("compile \"com.google.firebase:firebase-core:16.0.3\"\tcompile \"com.google.firebase:firebase-config:16.0.0\"");
		}
	}

	public static string[] RepositoriesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("maven { url 'https://maven.google.com' }");
		}
	}

	public static DefaultValueStruct[] DefaultValues
	{
		get
		{
			return ScriptableSingleton<LLFirebaseSettings>.Instance.defaultValues;
		}
	}

	public static string AppID
	{
		get
		{
			return ScriptableSingleton<LLFirebaseSettings>.Instance.appID;
		}
	}

	public static string GCMSenderID
	{
		get
		{
			return ScriptableSingleton<LLFirebaseSettings>.Instance.gcmSenderID;
		}
	}

	public static string BunldeID
	{
		get
		{
			return Application.identifier;
		}
	}

	public static string ApiKey
	{
		get
		{
			return ScriptableSingleton<LLFirebaseSettings>.Instance.apiKey;
		}
	}

	public static string ClientID
	{
		get
		{
			return ScriptableSingleton<LLFirebaseSettings>.Instance.clientID;
		}
	}

	public static long CacheExpiration
	{
		get
		{
			return ScriptableSingleton<LLFirebaseSettings>.Instance.cacheExpiration;
		}
	}
}
