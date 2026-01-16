using System.Collections.Generic;
using UnityEngine;

public class TestAppsflyer : MonoBehaviour
{
	private void OnGUI()
	{
		float num = 0.1f;
		float num2 = 0.05f;
		float num3 = 0.08f;
		float num4 = 0.8f;
		float num5 = 0.06f;
		GUI.skin.button.fontSize = (int)(0.035f * (float)Screen.height);
		Rect position = new Rect(num * (float)Screen.width, (num2 + num3 * 2f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		GUI.Button(position, "APP ID = " + LLAppsflyerSettings.AppID());
		Rect position2 = new Rect(num * (float)Screen.width, (num2 + num3 * 3f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		GUI.Button(position2, "DEV KEY = " + LLAppsflyerSettings.DevKey());
		Rect position3 = new Rect(num * (float)Screen.width, (num2 + num3 * 5f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position3, "Initialize "))
		{
			LLAppsflyerManager.Initialize();
		}
		Rect position4 = new Rect(num * (float)Screen.width, (num2 + num3 * 7f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position4, "Send Event = TEST"))
		{
			LLAppsflyerManager.LogEvent("TEST", "080");
		}
		Rect position5 = new Rect(num * (float)Screen.width, (num2 + num3 * 8f) * (float)Screen.height, num4 * (float)Screen.width, num5 * (float)Screen.height);
		if (GUI.Button(position5, "Send Purchase = 0.66$"))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("af_content_id", "com.some.id");
			dictionary.Add("af_currency", "USD");
			dictionary.Add("af_revenue", "0.99");
			dictionary.Add("af_quantity", "1");
			LLAppsflyerManager.LogRichEvent("af_purchase", dictionary);
		}
	}
}
