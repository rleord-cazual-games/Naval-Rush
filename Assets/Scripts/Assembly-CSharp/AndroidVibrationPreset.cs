using System;

[Serializable]
public struct AndroidVibrationPreset
{
	public VibrationType type;

	public long milliseconds;

	public int amplitude;

	public bool lowAmplitude;

	public bool disabled;

	public AndroidVibrationPreset(VibrationType type, long milliseconds, int amplitude, bool lowAmplitude, bool disabled = false)
	{
		this.type = type;
		this.milliseconds = milliseconds;
		this.amplitude = amplitude;
		this.lowAmplitude = lowAmplitude;
		this.disabled = disabled;
	}
}
