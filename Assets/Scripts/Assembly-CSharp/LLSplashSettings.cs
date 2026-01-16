using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LLSplashSettings")]
public class LLSplashSettings : ScriptableSingleton<LLSplashSettings>
{
	[SerializeField]
	[HideInInspector]
	private string[] splashNames;

	[SerializeField]
	private bool additionalScreens;

	[SerializeField]
	private List<SplashInfo> splashInfos;

	public string[] SplashNames
	{
		get
		{
			return splashNames;
		}
		set
		{
			splashNames = value;
		}
	}

	public List<SplashInfo> SplashInfos
	{
		get
		{
			if (splashInfos == null)
			{
				splashInfos = new List<SplashInfo>();
			}
			return splashInfos;
		}
		set
		{
			splashInfos = value;
		}
	}

	public bool AdditionalScreens
	{
		get
		{
			return additionalScreens;
		}
	}
}
