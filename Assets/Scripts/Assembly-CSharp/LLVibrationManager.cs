using UnityEngine;

public class LLVibrationManager : MonoBehaviour
{
	private const string METHOD_PLAY_VIBRATION = "LLVibrationManagerPlayVibration";

	public const string VIBRATION_KEY = "Vibration";

	private static bool? isAnyVibrationAvailable;

	public static bool IsVibrationEnabled
	{
		get
		{
			return CustomPlayerPrefs.GetBool("Vibration", true);
		}
		set
		{
			CustomPlayerPrefs.SetBool("Vibration", value);
		}
	}

	public static bool IsAnyVibrationAvailable
	{
		get
		{
			if (!isAnyVibrationAvailable.HasValue)
			{
				bool flag = false;
				flag = true;
				isAnyVibrationAvailable = flag;
			}
			return isAnyVibrationAvailable.Value;
		}
	}

	public static void Initialize()
	{
	}

	public static void PlayVibration(VibrationType vibrationType)
	{
		if (IsVibrationEnabled && ScriptableSingleton<LLVibrationSettings>.Instance.IsVibrationOn() && vibrationType != VibrationType.None)
		{
			AndroidVibrationPreset androidVibrationPreset = ScriptableSingleton<LLVibrationSettings>.Instance.GetAndroidVibrationPreset(vibrationType);
			if (!androidVibrationPreset.disabled)
			{
				LLAndroidJavaSingletone<LLVibrationManager>.CallStatic("LLVibrationManagerPlayVibration", androidVibrationPreset.milliseconds, androidVibrationPreset.amplitude, androidVibrationPreset.lowAmplitude);
			}
		}
	}

	public static bool IsVibrationAvailable(VibrationType vibrationType)
	{
		return false;
	}
}
