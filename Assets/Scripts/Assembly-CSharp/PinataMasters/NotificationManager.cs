using System;
using UnityEngine;

namespace PinataMasters
{
	public static class NotificationManager
	{
		private const string key = "NOTIFICATIONS";

		private const int MAX_NOTIFICATION_HOUR = 23;

		private const int MIN_NOTIFICATION_HOUR = 10;

		private const int HOURS_IN_DAY = 24;

		public static void Init()
		{
			Unregister();
			Sheduler.OnGameFocus += OnFocus;
			Sheduler.OnGameQuit += Register;
		}

		private static void OnFocus(bool focus)
		{
			if (focus)
			{
				Unregister();
			}
			else
			{
				Register();
			}
		}

		private static void Unregister()
		{
			UnregisteLocalNotifications("NOTIFICATIONS");
		}

		private static void Register()
		{
			RegisteLocalNotification("NOTIFICATIONS", "Max amount of coins for being offline is now available!", OfflineReward.GetFullReward());
			RegisteLocalNotification("NOTIFICATIONS", "A daily gift is waiting for you! Just take it!", DailyGifts.GetTime());
		}

		private static void RegisteLocalNotification(string notificationKey, string text, DateTime date)
		{
			date = VerifyDate(date);
			LLNotificationManager.ScheduleLocalNotification(notificationKey, text, LLNotificationSettings.IconFileName(), Application.productName, text, date);
		}

		private static void UnregisteLocalNotifications(string notificationKey)
		{
			LLNotificationManager.CancelAllLocalNotification(notificationKey);
		}

		private static DateTime VerifyDate(DateTime nextNotificationTime)
		{
			DateTime result = nextNotificationTime;
			if (nextNotificationTime.Hour < 10)
			{
				result = result.AddHours(10 - result.Hour);
			}
			else if (nextNotificationTime.Hour > 23)
			{
				result = result.AddHours(10 - result.Hour + 24);
			}
			return result;
		}
	}
}
