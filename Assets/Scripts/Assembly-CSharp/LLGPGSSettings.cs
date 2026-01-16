using UnityEngine;

[CreateAssetMenu(fileName = "LLGPGSSettings")]
public class LLGPGSSettings : ScriptableSingleton<LLGPGSSettings>
{
	private const string DEPENDENCIES_GRADLE_ELEMENTS = "compile \"com.google.android.gms:play-services-auth:$GOOGLE_PLAY_SERVICES\"\tcompile \"com.google.android.gms:play-services-games:$GOOGLE_PLAY_SERVICES\"\tcompile \"com.android.support:support-fragment:$SUPPORT_V7\"";

	[Header("App id")]
	public string appId = string.Empty;

	[Header("Web client id (optionaly)")]
	public string webClientId = string.Empty;

	[Header("Android Settings")]
	public AndroidBuildSettings androidSettings;

	public static AndroidBuildSettings AndroidSettings
	{
		get
		{
			return ScriptableSingleton<LLGPGSSettings>.Instance.androidSettings;
		}
		set
		{
			ScriptableSingleton<LLGPGSSettings>.Instance.androidSettings = value;
		}
	}

	public static string[] DependenciesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("compile \"com.google.android.gms:play-services-auth:$GOOGLE_PLAY_SERVICES\"\tcompile \"com.google.android.gms:play-services-games:$GOOGLE_PLAY_SERVICES\"\tcompile \"com.android.support:support-fragment:$SUPPORT_V7\"");
		}
	}

	public static string AppId()
	{
		return ScriptableSingleton<LLGPGSSettings>.Instance.appId;
	}

	public static string WebClientId()
	{
		return ScriptableSingleton<LLGPGSSettings>.Instance.webClientId;
	}
}
