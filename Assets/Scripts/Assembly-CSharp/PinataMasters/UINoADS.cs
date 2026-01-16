using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UINoADS : UITweensUnit<UnitResult>
	{
		[SerializeField]
		private TweenImageColor tweenColor;

		[Header("Content")]
		[SerializeField]
		private Button okButton;

		protected override void Awake()
		{
			base.Awake();
			okButton.onClick.AddListener(delegate
			{
				Hide();
			});
		}

		public void Show(Action OnHided = null)
		{
			Show((Action<UnitResult>)delegate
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
