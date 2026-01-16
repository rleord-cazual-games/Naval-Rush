using System;
using UnityEngine;

namespace PinataMasters
{
	[CreateAssetMenu]
	public class DailyGifts : ScriptableObject
	{
		private const string PATH_RESOURCES = "Game/DailyGifts";

		private const string LAST_DATE_GET = "last_get_gift_date";

		private const string DAILY_GIFT_DAY = "daily_gift_day";

		[SerializeField]
		private float cycleMultiplier;

		[SerializeField]
		private DailyGiftConfig[] rewardConfig;

		[SerializeField]
		private TypeReward[] rewards;

		private static DailyGifts instance;

		public static int NumberDays
		{
			get
			{
				return Instance.rewards.Length;
			}
		}

		private static DateTime LastDateGet
		{
			get
			{
				return CustomPlayerPrefs.GetDateTime("last_get_gift_date", DateTime.Now.AddDays(-1.0));
			}
			set
			{
				CustomPlayerPrefs.SetDateTime("last_get_gift_date", value);
			}
		}

		public static int DailyGiftDay
		{
			get
			{
				return CustomPlayerPrefs.GetInt("daily_gift_day", 0);
			}
			private set
			{
				CustomPlayerPrefs.SetInt("daily_gift_day", value);
			}
		}

		public static bool IsGiftAvailable
		{
			get
			{
				LastDateGet = ((!(DateTime.Now < LastDateGet)) ? LastDateGet : DateTime.Now);
				return DateTime.Now.Subtract(LastDateGet).Days > 0;
			}
		}

		private static DailyGifts Instance
		{
			get
			{
				instance = instance ?? ((DailyGifts)Resources.Load("Game/DailyGifts"));
				return instance;
			}
		}

		public static void TakeGift()
		{
			Player.AddCoins(GetConfigsByDay(DailyGiftDay).reward);
			LastDateGet = DateTime.Now;
			DailyGiftDay++;
		}

		public static DailyGiftConfig GetConfigsByDay(int day)
		{
			int num = day / NumberDays;
			TypeReward type = Instance.rewards[day % NumberDays];
			DailyGiftConfig result = Array.Find(Instance.rewardConfig, (DailyGiftConfig c) => c.type == type);
			result.reward = (uint)((float)result.reward * ((num <= 0) ? 1f : (Instance.cycleMultiplier * (float)num)));
			return result;
		}

		public static DateTime GetTime()
		{
			return DateTime.Now + new TimeSpan(24, 0, 0);
		}
	}
}
