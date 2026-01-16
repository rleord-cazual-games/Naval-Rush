using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	[RequireComponent(typeof(GraphicRaycaster))]
	public class UIUnit<T> : Unit<T> where T : UnitResult
	{
		private GraphicRaycaster graphicRaycaster;

		protected virtual void Awake()
		{
			graphicRaycaster = GetComponent<GraphicRaycaster>();
			graphicRaycaster.enabled = false;
		}

		public override void Show(Action<T> onHided = null)
		{
			base.Show(onHided);
			base.gameObject.SetActive(true);
		}

		public virtual void Hide(T result = null)
		{
			graphicRaycaster.enabled = false;
		}

		protected void Showed()
		{
			graphicRaycaster.enabled = true;
		}

		protected override void Hided(T result = null)
		{
			base.Hided(result);
			base.gameObject.SetActive(false);
		}
	}
}
