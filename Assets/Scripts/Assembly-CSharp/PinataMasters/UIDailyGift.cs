using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UIDailyGift : UIUnit<UnitResult>
	{
		private const string DAY_INFO = "Day {0}";

		[Header("Content")]
		[SerializeField]
		private Button buttonCollect;

		[SerializeField]
		private Text todayDate;

		[SerializeField]
		private Text todayReward;

		[SerializeField]
		private Image bigImage;

		[SerializeField]
		private UIDailyGiftCell[] dayCells;

		protected override void Awake()
		{
			base.Awake();
			buttonCollect.onClick.AddListener(Collect);
		}

		public override void Show(Action<UnitResult> onHided)
		{
			base.Show(onHided);
			int dailyGiftDay = DailyGifts.DailyGiftDay;
			todayDate.text = string.Format("Day {0}", (dailyGiftDay + 1).ToString());
			todayReward.text = DailyGifts.GetConfigsByDay(dailyGiftDay).reward.ToShortFormat();
			bigImage.sprite = DailyGifts.GetConfigsByDay(dailyGiftDay).bigCoins;
			bigImage.SetNativeSize();
			int num = dayCells.Length * (dailyGiftDay / DailyGifts.NumberDays);
			for (int i = 0; i < DailyGifts.NumberDays; i++)
			{
				dayCells[i].Init(i + num);
			}
			Showed();
			if (!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
			{
				IronSource.HideBanner();
			}
		}

		public override void Hide(UnitResult result = null)
		{
			base.Hide(result);
			Hided();
			if (!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
			{
				IronSource.ShowBanner();
			}
		}

		private void Collect()
		{
			DailyGifts.TakeGift();
			StartCoroutine(HideScreen());
		}

		private IEnumerator HideScreen()
		{
			yield return new WaitForSeconds(0.7f);
			Hide();
		}
	}
}
