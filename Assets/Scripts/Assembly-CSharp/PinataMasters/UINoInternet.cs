using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UINoInternet : UITweensUnit<UnitResult>
	{
		[SerializeField]
		private TweenImageColor tweenColor;

		[Header("Content")]
		[SerializeField]
		private Button okButton;

		private static UINoInternet instance;

		protected override void Awake()
		{
			base.Awake();
			instance = this;
			base.gameObject.SetActive(false);
			okButton.onClick.AddListener(delegate
			{
				Hide();
			});
		}

		public static void Show(Action OnHided = null)
		{
			instance.Show((Action<UnitResult>)delegate
			{
				OnHided();
			});
		}

		public override void Show(Action<UnitResult> onHided = null)
		{
			base.Show(onHided);
			tweenColor.Duration = durationShow;
			tweenColor.Play();
		}

		public override void Hide(UnitResult result = null)
		{
			base.Hide(result);
			tweenColor.Duration = durationHide;
			tweenColor.Play(null, false);
		}
	}
}
