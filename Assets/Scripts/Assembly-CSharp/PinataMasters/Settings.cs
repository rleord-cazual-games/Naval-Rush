namespace PinataMasters
{
	public static class Settings
	{
		private const string VIBRATION_KEY = "Vibration";

		private const string SOUND_KEY = "Sound";

		public static bool IsVibrationEnable
		{
			get
			{
				return CustomPlayerPrefs.GetBool("Vibration", true);
			}
			set
			{
				CustomPlayerPrefs.SetBool("Vibration", value, true);
			}
		}

		public static bool IsSoundEnable
		{
			get
			{
				return CustomPlayerPrefs.GetBool("Sound", true);
			}
			set
			{
				CustomPlayerPrefs.SetBool("Sound", value, true);
			}
		}
	}
}
