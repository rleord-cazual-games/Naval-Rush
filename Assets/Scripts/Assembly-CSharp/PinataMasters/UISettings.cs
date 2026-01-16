using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class UISettings : UITweensUnit<UnitResult>
	{
		private const string VIBRATION_TEXT = "Vibration: ";

		private const string SOUND_TEXT = "Sounds: ";

		[SerializeField]
		private TweenImageColor tweenColor;

		[Header("Content")]
		[SerializeField]
		private Button buttonSound;

		[SerializeField]
		private Text buttonSoundText;

		[SerializeField]
		private Button buttonVibration;

		[SerializeField]
		private Text buttonVibrationText;

		[SerializeField]
		private Button buttonClose;

		protected override void Awake()
		{
			base.Awake();
			buttonSound.onClick.AddListener(Sound);
			buttonVibration.onClick.AddListener(Vibrations);
			buttonClose.onClick.AddListener(Close);
		}

		public void Show()
		{
			Show(null);
			buttonSoundText.text = "Sounds: " + ((!AudioListener.pause) ? "ON" : "OFF");
			buttonVibrationText.text = "Vibration: " + ((!LLVibrationManager.IsVibrationEnabled) ? "OFF" : "ON");
			tweenColor.Duration = durationShow;
			tweenColor.Play();
		}

		public void Hide()
		{
			Hide(null);
			tweenColor.Duration = durationHide;
			tweenColor.Play(null, false);
		}

		private void Close()
		{
			Hide();
		}

		private void Sound()
		{
			Settings.IsSoundEnable = !Settings.IsSoundEnable;
			AudioListener.pause = !Settings.IsSoundEnable;
			buttonSoundText.text = "Sounds: " + ((!AudioListener.pause) ? "ON" : "OFF");
		}

		private void Vibrations()
		{
			Settings.IsVibrationEnable = !Settings.IsVibrationEnable;
			LLVibrationManager.IsVibrationEnabled = Settings.IsVibrationEnable;
			buttonVibrationText.text = "Vibration: " + ((!LLVibrationManager.IsVibrationEnabled) ? "OFF" : "ON");
		}
	}
}
