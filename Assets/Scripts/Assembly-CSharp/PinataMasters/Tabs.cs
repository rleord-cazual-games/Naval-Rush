using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class Tabs : MonoBehaviour
	{
		[Serializable]
		private struct Tab
		{
			public Button Button;

			public RectTransform Panel;
		}

		[SerializeField]
		private Tab[] tabs;

		[SerializeField]
		private uint selected;

		[Header("Vibration")]
		[SerializeField]
		private VibrationType buttonClickVibrationType;

		private void Awake()
		{
			Tab[] array = tabs;
			for (int i = 0; i < array.Length; i++)
			{
				Tab tab = array[i];
				tab.Button.onClick.AddListener(delegate
				{
					OnClickTabButton(tab);
				});
			}
			OnClickTabButton(tabs[Mathf.Min((int)selected, tabs.Length - 1)]);
		}

		private void OnClickTabButton(Tab clickTab)
		{
			LLVibrationManager.PlayVibration(buttonClickVibrationType);
			Tab[] array = tabs;
			for (int i = 0; i < array.Length; i++)
			{
				Tab tab = array[i];
				tab.Button.GetComponent<MultiImageButton>().Interactable(true);
				tab.Panel.gameObject.SetActive(false);
			}
			clickTab.Button.GetComponent<MultiImageButton>().Interactable(false);
			clickTab.Panel.gameObject.SetActive(true);
			clickTab.Button.transform.SetAsLastSibling();
		}
	}
}
