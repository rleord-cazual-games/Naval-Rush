using UnityEngine;

[CreateAssetMenu(fileName = "TargetSettings")]
public class TargetSettings : ScriptableSingleton<TargetSettings>
{
	private enum TargetType
	{
		F2P = 1,
		AdFree = 2
	}

	[SerializeField]
	private TargetType applicationType;

	[SerializeField]
	private string applicationIdentifier;

	[SerializeField]
	private string applicationName;

	[SerializeField]
	private string applicationCompany;

	[SerializeField]
	private string unityProjectID;

	[SerializeField]
	private string bundleVersion;

	private bool isAdFree;

	public static bool IsAdFree
	{
		get
		{
			return ScriptableSingleton<TargetSettings>.Instance.isAdFree;
		}
	}

	private void Awake()
	{
		isAdFree = applicationType == TargetType.AdFree;
	}

	public static string TargetApplicationIdentifier()
	{
		return ScriptableSingleton<TargetSettings>.Instance.applicationIdentifier;
	}

	public static string TargetApplicationName()
	{
		return ScriptableSingleton<TargetSettings>.Instance.applicationName;
	}

	public static string TargetApplicationCompany()
	{
		return ScriptableSingleton<TargetSettings>.Instance.applicationCompany;
	}

	public static string TargetUnityProjectID()
	{
		return ScriptableSingleton<TargetSettings>.Instance.unityProjectID;
	}

	public static string BundleVersion()
	{
		return ScriptableSingleton<TargetSettings>.Instance.bundleVersion;
	}
}
