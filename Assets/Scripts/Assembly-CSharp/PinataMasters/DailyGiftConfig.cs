using System;
using UnityEngine;

namespace PinataMasters
{
	[Serializable]
	public struct DailyGiftConfig
	{
		public TypeReward type;

		public uint reward;

		public Sprite backSimple;

		public Sprite backToday;

		public Sprite coinsClaimed;

		public Sprite coinsToday;

		public Sprite coinsFuture;

		public Sprite bigCoins;
	}
}
