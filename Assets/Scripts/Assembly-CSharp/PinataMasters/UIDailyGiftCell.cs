using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UIDailyGiftCell : MonoBehaviour
	{
		private const string CLAIMED = "Claimed";

		private const string TODAY = "Today";

		private const string FUTURE = "Day {0}";

		private const int sizeFontClaimped = 36;

		private const int sizeFontToday = 40;

		private const int sizeFontFuture = 36;

		private static readonly Color colorClaimped = new Color(209f, 176f, 255f);

		private static readonly Color colorToday = Color.white;

		private static readonly Color colorFuture = Color.white;

		[SerializeField]
		private Image back;

		[SerializeField]
		private Image coins;

		[SerializeField]
		private Text info;

		[SerializeField]
		private GameObject label;

		[SerializeField]
		private Text labelText;

		public void Init(int day)
		{
			DailyGiftConfig configsByDay = DailyGifts.GetConfigsByDay(day);
			if (day < DailyGifts.DailyGiftDay)
			{
				back.sprite = configsByDay.backSimple;
				coins.sprite = configsByDay.coinsClaimed;
				info.text = "Claimed";
				info.color = colorClaimped;
				info.fontSize = 36;
				label.SetActive(false);
			}
			else if (day == DailyGifts.DailyGiftDay)
			{
				back.sprite = configsByDay.backToday;
				coins.sprite = configsByDay.coinsToday;
				info.text = "Today";
				info.color = colorToday;
				info.fontSize = 40;
				label.SetActive(true);
				labelText.text = configsByDay.reward.ToShortFormat();
			}
			else
			{
				back.sprite = configsByDay.backSimple;
				coins.sprite = configsByDay.coinsFuture;
				info.text = string.Format("Day {0}", (day + 1).ToString());
				info.color = colorFuture;
				info.fontSize = 36;
				label.SetActive(true);
				labelText.text = configsByDay.reward.ToShortFormat();
			}
		}
	}
}
