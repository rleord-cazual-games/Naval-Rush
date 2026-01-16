using System;
using UnityEngine;

namespace PinataMasters
{
	public class ScenePlayer : MonoBehaviour
	{
		private UIPlayerMenu uiPlayerMenu;

		private UISettings uiSettings;

		private UISubscriptionSmart uiSubscription;

		public bool IsSmartPopUpShowing
		{
			get
			{
				return uiSubscription.IsPopUpShowing;
			}
		}

		private void Awake()
		{
			uiPlayerMenu = GetComponentInChildren<UIPlayerMenu>(true);
			uiSettings = GetComponentInChildren<UISettings>(true);
			uiSubscription = GetComponentInChildren<UISubscriptionSmart>(true);
			UIPlayerMenu.OnSettingsClick += OnSettingsClick;
			UIPlayerMenu.OnSubscriptionClick += OnSubscriptionClick;
		}

		private void OnDestroy()
		{
			UIPlayerMenu.OnSettingsClick -= OnSettingsClick;
			UIPlayerMenu.OnSubscriptionClick -= OnSubscriptionClick;
		}

		public void Show(Action OnHidedCallback)
		{
			uiPlayerMenu.Show(delegate
			{
				OnHidedCallback();
			});
		}

		private void OnSettingsClick()
		{
			uiSettings.Show();
		}

		private void OnSubscriptionClick()
		{
			uiSubscription.Show();
		}
	}
}
