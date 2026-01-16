using System;
using UnityEngine;

namespace PinataMasters
{
	public class UIPlayerUpgrateMenu : UIShowable
	{
		[SerializeField]
		private TweenAnchorPosition showTween;

		[SerializeField]
		private TweenAnchorPosition hideTween;

		private void Start()
		{
			RectTransform component = showTween.GetComponent<RectTransform>();
			float num = Mathf.Abs(component.sizeDelta.y);
			component.anchoredPosition -= Vector2.up * num;
		}

		public override void Show(Action onFinish = null)
		{
			base.Show(onFinish);
			showTween.Play(base.FinishShow);
		}

		public override void Hide(Action onFinish = null)
		{
			base.Hide(onFinish);
			hideTween.Play(base.FinishHide);
		}
	}
}
