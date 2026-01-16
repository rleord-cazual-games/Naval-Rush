using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LLVibrationSettings")]
public class LLVibrationSettings : ScriptableSingleton<LLVibrationSettings>
{
	private Dictionary<VibrationType, AndroidVibrationPreset> defaultAndroidPresets;

	[SerializeField]
	private bool isVibrationOn = true;

	[SerializeField]
	private List<AndroidVibrationPreset> vibrationSettingsList = new List<AndroidVibrationPreset>
	{
		new AndroidVibrationPreset(VibrationType.Pop, 15L, 10, true),
		new AndroidVibrationPreset(VibrationType.Peek, 15L, 10, true),
		new AndroidVibrationPreset(VibrationType.NotificationError, 15L, 20, true),
		new AndroidVibrationPreset(VibrationType.NotificationSuccess, 15L, 20, true),
		new AndroidVibrationPreset(VibrationType.NotificationWarning, 15L, 20, true),
		new AndroidVibrationPreset(VibrationType.ImpactLight, 10L, 25, true),
		new AndroidVibrationPreset(VibrationType.ImpactMedium, 15L, 100, false),
		new AndroidVibrationPreset(VibrationType.ImpactHeavy, 35L, 200, false),
		new AndroidVibrationPreset(VibrationType.Selection, 15L, 15, true),
		new AndroidVibrationPreset(VibrationType.Failed, 150L, 70, false),
		new AndroidVibrationPreset(VibrationType.Cancel, 50L, 70, false),
		new AndroidVibrationPreset(VibrationType.TryAgain, 150L, 50, false),
		new AndroidVibrationPreset(VibrationType.Standard, 150L, 50, false),
		new AndroidVibrationPreset(VibrationType.Alert, 150L, 50, false)
	};

	public Dictionary<VibrationType, AndroidVibrationPreset> DefaultAndroidPresets
	{
		get
		{
			if (defaultAndroidPresets == null)
			{
				SetDefaultAndroidPresets();
			}
			return defaultAndroidPresets;
		}
	}

	public bool IsVibrationOn()
	{
		return isVibrationOn;
	}

	public AndroidVibrationPreset GetAndroidVibrationPreset(VibrationType type)
	{
		return DefaultAndroidPresets[type];
	}

	private void SetDefaultAndroidPresets()
	{
		defaultAndroidPresets = new Dictionary<VibrationType, AndroidVibrationPreset>();
		foreach (AndroidVibrationPreset vibrationSettings in vibrationSettingsList)
		{
			defaultAndroidPresets.Add(vibrationSettings.type, vibrationSettings);
		}
	}
}
