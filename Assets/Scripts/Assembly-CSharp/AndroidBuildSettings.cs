using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AndroidBuildSettings
{
	[Header("Manifest")]
	[SerializeField]
	private AndroidManifestElement[] androidManifestElements;

	[Header("Gradle")]
	[SerializeField]
	private bool isUseStartGradleElements;

	[SerializeField]
	private AndroidGradleElement[] androidGradleElements;

	private string[] dependenciesGradleElements;

	private string[] repositoriesGradleElements;

	public AndroidGradleElement[] AndroidGradleElements
	{
		get
		{
			return androidGradleElements;
		}
	}

	public AndroidManifestElement[] AndroidManifestElements
	{
		get
		{
			return androidManifestElements;
		}
		set
		{
			androidManifestElements = value;
		}
	}

	public bool IsUseStartGradleElements
	{
		get
		{
			return isUseStartGradleElements;
		}
		set
		{
			isUseStartGradleElements = value;
		}
	}

	public AndroidBuildSettings(string[] dependenciesGradle = null, string[] repositoriesGradle = null)
	{
		SetGradleElements(dependenciesGradle, repositoriesGradle);
	}

	public void SetKeysToManifest(params string[] keys)
	{
		if (androidManifestElements != null && androidManifestElements.Length > 0)
		{
			AndroidManifestElement[] array = androidManifestElements;
			foreach (AndroidManifestElement androidManifestElement in array)
			{
				androidManifestElement.SetValues(keys);
			}
		}
	}

	public void SetGradleElements(string[] dependenciesGradle = null, string[] repositoriesGradle = null)
	{
		dependenciesGradleElements = dependenciesGradle;
		repositoriesGradleElements = repositoriesGradle;
		UpdateElements();
	}

	public void UpdateElements()
	{
		List<AndroidGradleElement> list = new List<AndroidGradleElement>();
		if (dependenciesGradleElements != null)
		{
			string[] array = dependenciesGradleElements;
			foreach (string additionalText in array)
			{
				list.Add(new AndroidGradleElement(AndroidGradleTagType.Dependencies, additionalText));
			}
		}
		if (repositoriesGradleElements != null)
		{
			string[] array2 = repositoriesGradleElements;
			foreach (string additionalText2 in array2)
			{
				list.Add(new AndroidGradleElement(AndroidGradleTagType.Repositories, additionalText2));
			}
		}
		androidGradleElements = list.ToArray();
	}

	public bool IsSettingsChange(string[] dependenciesGradle, string[] repositoriesGradle)
	{
		bool result = false;
		if (!AndroidSettingUtils.IsArraysEquals(dependenciesGradle, dependenciesGradleElements) || !AndroidSettingUtils.IsArraysEquals(repositoriesGradle, repositoriesGradleElements))
		{
			result = true;
		}
		return result;
	}
}
