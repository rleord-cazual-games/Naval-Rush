using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UISocialPopUp : UITweensUnit<UnitResult>
	{
		[SerializeField]
		private TweenImageColor tweenColor;

		[Header("Content")]
		[SerializeField]
		private Button buttonSubscribe;

		[SerializeField]
		private Text textCoins;

		[SerializeField]
		private Button closeBottun;

		private uint coins;

		private string urlLink;

		protected override void Awake()
		{
			base.Awake();
			buttonSubscribe.onClick.AddListener(Subscribe);
			closeBottun.onClick.AddListener(ClosePopUp);
		}

		public void Show(string urlLink, uint coins, Action onHided)
		{
			this.urlLink = urlLink;
			this.coins = coins;
			textCoins.text = "+" + coins;
			Show(delegate
			{
				onHided();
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

		private void Subscribe()
		{
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				UINoInternet.Show();
			}
			else
			{
				Player.AddCoins(coins);
				LLPromoFetchManager.VisitActiveUnit(LLPromoVisitType.Opened);
				Application.OpenURL(urlLink);
			}
			Hide();
		}

		private void ClosePopUp()
		{
			LLPromoFetchManager.VisitActiveUnit(LLPromoVisitType.Skipped);
			Hide();
		}
	}
}
