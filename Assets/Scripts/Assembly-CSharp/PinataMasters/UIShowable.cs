using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	[RequireComponent(typeof(GraphicRaycaster))]
	public class UIShowable : MonoBehaviour
	{
		protected GraphicRaycaster graphicRaycaster;

		private Action onFinishShow;

		private Action onFinishHide;

		private bool debugShowFlag;

		protected virtual void Awake()
		{
			graphicRaycaster = GetComponent<GraphicRaycaster>();
			graphicRaycaster.enabled = false;
		}

		public virtual void Show(Action onFinish = null)
		{
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(true);
				debugShowFlag = true;
			}
			onFinishShow = onFinish ?? ((Action)delegate
			{
			});
		}

		public virtual void Hide(Action onFinish = null)
		{
			graphicRaycaster.enabled = false;
			onFinishHide = onFinish ?? ((Action)delegate
			{
			});
		}

		protected void FinishShow()
		{
			graphicRaycaster.enabled = true;
			onFinishShow();
		}

		protected void FinishHide()
		{
			onFinishHide();
			if (debugShowFlag)
			{
				base.gameObject.SetActive(false);
			}
		}
	}
}
