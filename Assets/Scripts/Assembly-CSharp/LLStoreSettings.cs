using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LLStoreSettings")]
public class LLStoreSettings : ScriptableSingleton<LLStoreSettings>
{
	[Header("iOS")]
	public List<string> subscriptionShopItemsIds = new List<string> { "diamondweekly", "diamondmonthly", "diamondyearly" };

	public string iTunesAppId = string.Empty;

	[Header("Android")]
	public string googlePlayAppPublicKey = string.Empty;

	private static List<string> subscriptionStoreItemsIds;

	public static List<string> SubscriptionStoreItemsIDs
	{
		get
		{
			if (subscriptionStoreItemsIds == null)
			{
				subscriptionStoreItemsIds = new List<string>();
				string text = Application.identifier + ".iap.";
				int i = 0;
				for (int count = ScriptableSingleton<LLStoreSettings>.Instance.subscriptionShopItemsIds.Count; i < count; i++)
				{
					subscriptionStoreItemsIds.Add(text + ScriptableSingleton<LLStoreSettings>.Instance.subscriptionShopItemsIds[i]);
				}
			}
			return subscriptionStoreItemsIds;
		}
	}

	public static string ITunesAppId
	{
		get
		{
			return ScriptableSingleton<LLStoreSettings>.Instance.iTunesAppId;
		}
	}

	public static string GooglePlayAppPublicKey()
	{
		return ScriptableSingleton<LLStoreSettings>.Instance.googlePlayAppPublicKey;
	}
}
