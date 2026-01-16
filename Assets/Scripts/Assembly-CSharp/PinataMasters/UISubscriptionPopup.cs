using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UISubscriptionPopup : UIUnit<UnitResult>
	{
		private const string PRIVACY_POLICY = "https://www.playgendary.com/privacy-policy/";

		private const string TERMS_OF_USE = "https://www.playgendary.com/terms-of-use/";

		private const string AUTO_RENEWABLE = "https://www.playgendary.com/auto-renewable-subscription-pinatamasters-android/";

		[SerializeField]
		protected Button privacyPolicyButton;

		[SerializeField]
		protected Button autoRenewableButton;

		[SerializeField]
		protected Button termsOfUseButton;

		[SerializeField]
		protected Button closeButton;

		public bool IsPopUpShowing { get; private set; }

		protected override void Awake()
		{
			base.Awake();
			privacyPolicyButton.onClick.AddListener(PrivacyPolicyButtonOnClick);
			termsOfUseButton.onClick.AddListener(TermsOfUseButtonOnClick);
			autoRenewableButton.onClick.AddListener(AutoRenewableButtonOnClick);
			closeButton.onClick.AddListener(ClosePopUp);
		}

		public override void Show(Action<UnitResult> onHided = null)
		{
			base.Show(onHided);
			Showed();
			IronSource.HideBanner();
			IsPopUpShowing = true;
		}

		public override void Hide(UnitResult result = null)
		{
			base.Hide(result);
			Hided();
			if (!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
			{
				IronSource.ShowBanner();
			}
			IsPopUpShowing = false;
		}

		protected virtual void EnableInput()
		{
			privacyPolicyButton.interactable = true;
			autoRenewableButton.interactable = true;
			termsOfUseButton.interactable = true;
			closeButton.interactable = true;
		}

		protected virtual void DisableInput()
		{
			privacyPolicyButton.interactable = false;
			autoRenewableButton.interactable = false;
			termsOfUseButton.interactable = false;
			closeButton.interactable = false;
		}

		private void PrivacyPolicyButtonOnClick()
		{
			Application.OpenURL("https://www.playgendary.com/privacy-policy/");
		}

		private void TermsOfUseButtonOnClick()
		{
			Application.OpenURL("https://www.playgendary.com/terms-of-use/");
		}

		private void AutoRenewableButtonOnClick()
		{
			Application.OpenURL("https://www.playgendary.com/auto-renewable-subscription-pinatamasters-android/");
		}

		private void ClosePopUp()
		{
			Hide();
		}
	}
}
