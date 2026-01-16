using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	[RequireComponent(typeof(Button))]
	public class ButtonEffect : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystem onClickEffect;

		[SerializeField]
		private VibrationType onClickVibration;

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
			Button.onClick.AddListener(PlayEffect);
		}

		private void PlayEffect()
		{
			if (onClickEffect != null)
			{
				onClickEffect.Play(true);
			}
			LLVibrationManager.PlayVibration(onClickVibration);
		}
	}
}
