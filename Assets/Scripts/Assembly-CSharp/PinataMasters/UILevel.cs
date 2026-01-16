using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UILevel : UITweensUnit<UnitResult>
	{
		[Header("Content")]
		[SerializeField]
		private RectTransform body;

		[SerializeField]
		private Image imageHealth;

		[SerializeField]
		private Text textAmmo;

		[SerializeField]
		private Text textCoins;

		private float maxHealthPinata;

		private Vector2 SaveTopOffset { get; set; }

		private Vector2 SaveTopWithBannerOffset { get; set; }

		protected override void Awake()
		{
			base.Awake();
			SaveTopOffset = new Vector2(body.anchorMax.x, body.anchorMax.y - SafeOffset.Top);
			SaveTopWithBannerOffset = new Vector2(body.anchorMax.x, body.anchorMax.y - SafeOffset.TopWithBanner);
			body.anchorMax = SaveTopOffset;
			IronSource.OnBannerShow += SetBannerOffset;
			IronSource.OnBannerHide += SetOffset;
		}

		private void OnDestroy()
		{
			IronSource.OnBannerShow -= SetBannerOffset;
			IronSource.OnBannerHide -= SetOffset;
		}

		public override void Show(Action<UnitResult> onHided = null)
		{
			base.Show(onHided);
			if (IronSource.IsBannerShowing)
			{
				SetBannerOffset();
			}
		}

		public void Coins(uint value)
		{
			textCoins.text = value.ToShortFormat();
		}

		public void Ammo(uint value)
		{
			textAmmo.text = value.ToString();
		}

		public void MaxHealthPinata(uint value)
		{
			maxHealthPinata = value;
		}

		public void HealthPinata(uint value)
		{
			imageHealth.fillAmount = 1f - (float)value / maxHealthPinata;
		}

		private void SetBannerOffset()
		{
			body.anchorMax = SaveTopWithBannerOffset;
		}

		private void SetOffset()
		{
			body.anchorMax = SaveTopOffset;
		}
	}
}
