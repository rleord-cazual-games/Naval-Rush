using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UIRateUs : UITweensUnit<UIRateUs.Result>
	{
		public class Result : UnitResult
		{
			public bool rate;
		}

		[SerializeField]
		private TweenImageColor tweenColor;

		[Header("Content")]
		[SerializeField]
		private Button buttonRate;

		[SerializeField]
		private Button buttonClose;

		protected override void Awake()
		{
			base.Awake();
			buttonRate.onClick.AddListener(Rate);
			buttonClose.onClick.AddListener(Close);
		}

		public void Show(uint coins, Action<Result> result)
		{
			Show(result);
			tweenColor.Duration = durationShow;
			tweenColor.Play();
		}

		public override void Hide(Result result = null)
		{
			base.Hide(result);
			tweenColor.Duration = durationHide;
			tweenColor.Play(null, false);
		}

		private void Rate()
		{
			Hide(new Result
			{
				rate = true
			});
		}

		private void Close()
		{
			Hide(new Result
			{
				rate = false
			});
		}
	}
}
