using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	[RequireComponent(typeof(Button))]
	public class ButtonSound : MonoBehaviour
	{
		[SerializeField]
		private AudioClip audioClip;

		private Button button;

		private Button Button
		{
			get
			{
				if (button == null)
				{
					button = GetComponent<Button>();
				}
				return button;
			}
		}

		private void Awake()
		{
			Button.onClick.AddListener(PlaySound);
		}

		private void PlaySound()
		{
			if (audioClip != null)
			{
				AudioSource.PlayClipAtPoint(audioClip, Vector3.zero);
			}
		}
	}
}
