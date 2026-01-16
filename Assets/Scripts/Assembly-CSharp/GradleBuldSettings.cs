using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GradleBuldSettings")]
public class GradleBuldSettings : ScriptableSingleton<GradleBuldSettings>
{
	private const string DEPENDENCIES_GRADLE_ELEMENTS = "compile \"com.android.support:appcompat-v7:$SUPPORT_V7\"\tcompile \"com.android.support:support-compat:$SUPPORT_V7\"\t//compile \"com.google.firebase:firebase-core:$GOOGLE_PLAY_SERVICES\"\tcompile 'com.google.code.gson:gson:2.8.2'\tcompile 'org.jsoup:jsoup:1.8.3'";

	[Header("Files to put in gradle root")]
	public string[] files;

	[Header("Android Settings")]
	public AndroidBuildSettings androidSettings;

	private Dictionary<AndroidGradleTagType, string> tagsInfos;

	private Dictionary<string, string> versionGradleTags;

	public static AndroidBuildSettings AndroidSettings
	{
		get
		{
			return ScriptableSingleton<GradleBuldSettings>.Instance.androidSettings;
		}
		set
		{
			ScriptableSingleton<GradleBuldSettings>.Instance.androidSettings = value;
		}
	}

	public static string[] DependenciesGradleElements
	{
		get
		{
			return AndroidSettingUtils.SplitString("compile \"com.android.support:appcompat-v7:$SUPPORT_V7\"\tcompile \"com.android.support:support-compat:$SUPPORT_V7\"\t//compile \"com.google.firebase:firebase-core:$GOOGLE_PLAY_SERVICES\"\tcompile 'com.google.code.gson:gson:2.8.2'\tcompile 'org.jsoup:jsoup:1.8.3'");
		}
	}

	private Dictionary<AndroidGradleTagType, string> TagsInfos
	{
		get
		{
			if (tagsInfos == null)
			{
				tagsInfos = new Dictionary<AndroidGradleTagType, string>();
				tagsInfos.Add(AndroidGradleTagType.Dependencies, "**DEPENDENCIES**");
				tagsInfos.Add(AndroidGradleTagType.Repositories, "**REPOSITORIES**");
			}
			return tagsInfos;
		}
	}

	public string[] Files()
	{
		return ScriptableSingleton<GradleBuldSettings>.Instance.files;
	}

	public string GetTagByType(AndroidGradleTagType type)
	{
		if (TagsInfos.ContainsKey(type))
		{
			return TagsInfos[type];
		}
		CustomDebug.LogError("Tag " + type.ToString() + " not found");
		return string.Empty;
	}
}
