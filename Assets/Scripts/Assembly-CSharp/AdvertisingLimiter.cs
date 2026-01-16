using System;

public static class AdvertisingLimiter
{
	public static float INTERSTITIAL_DELAY = 60f;

	public static float INTERSTITIAL_AFTER_VIDEO_DELAY = 60f;

	private static string LAST_VIDEO_WATCH_TIME = "last_video_watch_time";

	private static string LAST_INTERSTITIAL_WATCH_TIME = "last_interstitial_watch_time";

	public static DateTime LastInterstitialWatchTime
	{
		get
		{
			return CustomPlayerPrefs.GetDateTime(LAST_INTERSTITIAL_WATCH_TIME);
		}
		set
		{
			CustomPlayerPrefs.SetDateTime(LAST_INTERSTITIAL_WATCH_TIME, value);
		}
	}

	public static DateTime LastVideoWatchTime
	{
		get
		{
			return CustomPlayerPrefs.GetDateTime(LAST_VIDEO_WATCH_TIME);
		}
		set
		{
			CustomPlayerPrefs.SetDateTime(LAST_VIDEO_WATCH_TIME, value);
		}
	}
}
