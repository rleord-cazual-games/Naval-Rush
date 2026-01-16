using System;
using UnityEngine;

namespace PinataMasters
{
	public class UITweensUnit<T> : UIUnit<T> where T : UnitResult
	{
		[Header("Animation")]
		[SerializeField]
		[Range(0f, float.MaxValue)]
		protected float durationShow;

		[SerializeField]
		[Range(0f, float.MaxValue)]
		protected float durationHide;

		[SerializeField]
		private ShowHideTweens[] tweens;

		protected override void Awake()
		{
			base.Awake();
			ShowHideTweens[] array = tweens;
			foreach (ShowHideTweens showHideTweens in array)
			{
				showHideTweens.Show.Duration = durationShow;
				showHideTweens.Hide.Duration = durationHide;
			}
		}

		public override void Show(Action<T> onHided = null)
		{
			base.Show(onHided);
			for (int i = 0; i < tweens.Length; i++)
			{
				tweens[i].Show.Play((i != 0) ? null : new TweenAnchorPosition.OnFinish(base.Showed));
			}
		}

		public override void Hide(T result = null)
		{
			base.Hide(result);
			for (int i = 0; i < tweens.Length; i++)
			{
				tweens[i].Hide.Play((i != 0) ? null : ((TweenAnchorPosition.OnFinish)delegate
				{
					Hided(result);
				}));
			}
		}
	}
}
