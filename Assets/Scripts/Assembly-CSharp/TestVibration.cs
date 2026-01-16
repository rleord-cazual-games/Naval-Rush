using UnityEngine;

public class TestVibration : MonoBehaviour
{
	private void Start()
	{
		LLVibrationManager.Initialize();
	}

	private void DrawVibrationButton(float rectX, float rectY, float rectWidth, float rectHeight, VibrationType vibrationType)
	{
		Rect position = new Rect(rectX, rectY, rectWidth, rectHeight);
		string text = ((!LLVibrationManager.IsVibrationAvailable(vibrationType)) ? "- " : "+ ") + vibrationType;
		if (GUI.Button(position, text))
		{
			LLVibrationManager.PlayVibration(vibrationType);
		}
	}

	private void OnGUI()
	{
		int width = Screen.width;
		int height = Screen.height;
		float rectX = 0.1f * (float)width;
		float num = 0.03f * (float)height;
		float num2 = 0.06f * (float)height;
		float rectWidth = 0.8f * (float)width;
		float rectHeight = 0.05f * (float)height;
		GUI.skin.button.fontSize = (int)(0.035f * (float)Screen.height);
		DrawVibrationButton(rectX, num + num2 * 0f, rectWidth, rectHeight, VibrationType.Standard);
		DrawVibrationButton(rectX, num + num2 * 1f, rectWidth, rectHeight, VibrationType.Alert);
		DrawVibrationButton(rectX, num + num2 * 2f, rectWidth, rectHeight, VibrationType.Peek);
		DrawVibrationButton(rectX, num + num2 * 3f, rectWidth, rectHeight, VibrationType.Pop);
		DrawVibrationButton(rectX, num + num2 * 4f, rectWidth, rectHeight, VibrationType.Cancel);
		DrawVibrationButton(rectX, num + num2 * 5f, rectWidth, rectHeight, VibrationType.TryAgain);
		DrawVibrationButton(rectX, num + num2 * 6f, rectWidth, rectHeight, VibrationType.Failed);
		DrawVibrationButton(rectX, num + num2 * 7f, rectWidth, rectHeight, VibrationType.NotificationSuccess);
		DrawVibrationButton(rectX, num + num2 * 8f, rectWidth, rectHeight, VibrationType.NotificationWarning);
		DrawVibrationButton(rectX, num + num2 * 9f, rectWidth, rectHeight, VibrationType.NotificationError);
		DrawVibrationButton(rectX, num + num2 * 10f, rectWidth, rectHeight, VibrationType.ImpactLight);
		DrawVibrationButton(rectX, num + num2 * 11f, rectWidth, rectHeight, VibrationType.ImpactMedium);
		DrawVibrationButton(rectX, num + num2 * 12f, rectWidth, rectHeight, VibrationType.ImpactHeavy);
		DrawVibrationButton(rectX, num + num2 * 13f, rectWidth, rectHeight, VibrationType.Selection);
	}
}
