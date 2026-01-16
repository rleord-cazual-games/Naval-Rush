using UnityEngine;

[CreateAssetMenu(fileName = "LLPrivacySettings")]
public class LLPrivacySettings : ScriptableSingleton<LLPrivacySettings>
{
	private const string DEVELOPMENT_SERVER_URI = "https://game-users-storage-dev.playgendary.com/api";

	private const string PRODUCTION_SERVER_URI = "https://game-users-storage.playgendary.com/api";

	private const string DEPENDENCIES_GRADLE_ELEMENTS = "compile 'com.google.android.ads.consent:consent-library:1.0.4'";

	private const string REPOSITORIES_GRADLE_ELEMENTS = "maven { url 'https://maven.google.com' }";

	[Header("App ID")]
	[SerializeField]
	private string appID = string.Empty;

	[Header("App Key")]
	[SerializeField]
	private string developmentSecretKey = string.Empty;

	[SerializeField]
	private string productionSecretKey = string.Empty;

	[Header("Terms of use link")]
	[SerializeField]
	private string termsOfUseUri = "https://www.playgendary.com/terms_and_policy";

	[Header("Frequency for send data on server(seconds)")]
	[SerializeField]
	private float secondsForSendDataOnServer = 10f;

	[Header("Google Publisher Id")]
	[SerializeField]
	private string publisherID;

	[Header("Max Delay in seconds for EEA Location Response")]
	[SerializeField]
	private float maxSecondsBeforeEeaLocationResponse = 2f;

	[Header("Additional delay for logo fade")]
	[SerializeField]
	private float additionalDelayBeforeFirstGDPRPopup = -1f;

	[Header("Android Settings")]
	[SerializeField]
	private AndroidBuildSettings androidSettings;

	public static string AppId
	{
		get
		{
			return ScriptableSingleton<LLPrivacySettings>.Instance.appID;
		}
	}

	public static string SecretKey
	{
		get
		{
			return (!IsDebugBuild) ? ScriptableSingleton<LLPrivacySettings>.Instance.productionSecretKey : ScriptableSingleton<LLPrivacySettings>.Instance.developmentSecretKey;
		}
	}

	public static string ServerUri
	{
		get
		{
			return (!IsDebugBuild) ? "https://game-users-storage.playgendary.com/api" : "https://game-users-storage-dev.playgendary.com/api";
		}
	}

	public static string TermsOfUseUri
	{
		get
		{
			return ScriptableSingleton<LLPrivacySettings>.Instance.termsOfUseUri;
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

	public static float SecondsForSendDataOnServer
	{
		get
		{
			return ScriptableSingleton<LLPrivacySettings>.Instance.secondsForSendDataOnServer;
		}
	}

	public static string PublisherId
	{
		get
		{
			return ScriptableSingleton<LLPrivacySettings>.Instance.publisherID;
		}
	}

	public static float MaxSecondsBeforeEeaLocationResponse
	{
		get
		{
			return ScriptableSingleton<LLPrivacySettings>.Instance.maxSecondsBeforeEeaLocationResponse;
		}
	}

	public static float AdditionalDelayBeforeFirstGDPRPopup
	{
		get
		{
			return ScriptableSingleton<LLPrivacySettings>.Instance.additionalDelayBeforeFirstGDPRPopup;
		}
	}

	public static AndroidBuildSettings AndroidSettings
	{
		get
		{
			return ScriptableSingleton<LLPrivacySettings>.Instance.androidSettings;
		}
		set
		{
			ScriptableSingleton<LLPrivacySettings>.Instance.androidSettings = value;
		}
	}

	public static string[] DependenciesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("compile 'com.google.android.ads.consent:consent-library:1.0.4'");
		}
	}

	public static string[] RepositoriesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("maven { url 'https://maven.google.com' }");
		}
	}
}
