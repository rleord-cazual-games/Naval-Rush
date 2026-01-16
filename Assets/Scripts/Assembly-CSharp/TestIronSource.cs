using UnityEngine;

public class TestIronSource : MonoBehaviour
{
	private void OnGUI()
	{
		float num = 0.1f;
		float num2 = 0.05f;
		float num3 = 0.08f;
		float num4 = 0.8f;
		float num5 = 0.06f;
		GUI.skin.button.fontSize = (int)(0.035f * (float)Screen.height);
		Rect position = new Rect(num * (float)Screen.width, (num2 + num3 * 0f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		GUI.Button(position, "KEY = " + LLIronSourceSettings.AppKey);
		Rect position2 = new Rect(num * (float)Screen.width, (num2 + num3 * 1f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position2, "SetUserConsent"))
		{
			LLIronSourceManager.SetUserConsent(true);
		}
		Rect position3 = new Rect(num * (float)Screen.width, (num2 + num3 * 2f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position3, "Initialize "))
		{
			LLIronSourceManager.Initialize();
		}
		Rect position4 = new Rect(num * (float)Screen.width, (num2 + num3 * 3f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		GUI.Button(position4, "Interstitial Available == " + ((!LLIronSourceManager.IsInterstitialAvailable) ? "FALSE" : "TRUE"));
		Rect position5 = new Rect(num * (float)Screen.width, (num2 + num3 * 4f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position5, "Show Interstitial"))
		{
			LLIronSourceManager.ShowInterstitial();
		}
		Rect position6 = new Rect(num * (float)Screen.width, (num2 + num3 * 5f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		GUI.Button(position6, "Video Available == " + ((!LLIronSourceManager.IsVideoAvailable) ? "FALSE" : "TRUE"));
		Rect position7 = new Rect(num * (float)Screen.width, (num2 + num3 * 6f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position7, "Show Video"))
		{
			LLIronSourceManager.ShowVideo();
		}
		Rect position8 = new Rect(num * (float)Screen.width, (num2 + num3 * 7f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		GUI.Button(position8, "Version == " + LLIronSourceManager.GetVersion());
		Rect position9 = new Rect(num * (float)Screen.width, (num2 + num3 * 8f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		GUI.Button(position9, "Banner Available == " + ((!LLIronSourceManager.IsBannerAvailable) ? "FALSE" : "TRUE"));
		Rect position10 = new Rect(num * (float)Screen.width, (num2 + num3 * 9f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position10, "Show Banner"))
		{
			LLIronSourceManager.ShowBanner();
		}
		Rect position11 = new Rect(num * (float)Screen.width, (num2 + num3 * 10f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position11, "Hide Banner"))
		{
			LLIronSourceManager.HideBanner();
		}
	}
}
