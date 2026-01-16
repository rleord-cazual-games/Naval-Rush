using System;
using UnityEngine;

namespace PinataMasters
{
	public class OfflineReward
	{
		private const int OFFLINE_MINUTES_LIMIT = 180;

		private const string LAST_UTC_DATE = "LAST_UTC_DATE";

		private const string OFFLINE_COINS_BANK = "OFFLINE_COINS_BANK";

		private static DateTime LastUtcDate
		{
			get
			{
				return CustomPlayerPrefs.GetDateTime("LAST_UTC_DATE", DateTime.UtcNow);
			}
			set
			{
				CustomPlayerPrefs.SetDateTime("LAST_UTC_DATE", value);
			}
		}

		public static uint OfflineCoinsBank
		{
			get
			{
				return (uint)CustomPlayerPrefs.GetInt("OFFLINE_COINS_BANK", 0);
			}
			private set
			{
				CustomPlayerPrefs.SetInt("OFFLINE_COINS_BANK", (int)value);
			}
		}

		static OfflineReward()
		{
			Sheduler.OnGameQuit += SetLastGameDate;
			Sheduler.OnGameFocus += OnGameFocus;
			AddCoinsToBank();
		}

		public static DateTime GetFullReward()
		{
			return DateTime.Now + new TimeSpan(0, 180, 0);
		}

		public static uint TakeOfflineReward()
		{
			uint offlineCoinsBank = OfflineCoinsBank;
			OfflineCoinsBank = 0u;
			return offlineCoinsBank;
		}

		private static void AddCoinsToBank()
		{
			if (DateTime.UtcNow < LastUtcDate)
			{
				SetLastGameDate();
			}
			int num = Mathf.Clamp((int)(DateTime.UtcNow - LastUtcDate).TotalMinutes, 0, 180);
			OfflineCoinsBank += Player.GetOfflineReward(num);
		}

		private static void OnGameFocus(bool isGameFocus)
		{
			if (isGameFocus)
			{
				AddCoinsToBank();
			}
			else
			{
				SetLastGameDate();
			}
		}

		private static void SetLastGameDate()
		{
			LastUtcDate = DateTime.UtcNow;
		}
	}
}
