using System;
using UnityEngine;

public class ShopItemSubscription : ShopItem
{
	public static Action OnSubscriptionActive;

	[SerializeField]
	private SubscriptionItemType subscriptionType;

	public SubscriptionItemType SubscriptionType
	{
		get
		{
			return subscriptionType;
		}
	}

	public bool IsTrial
	{
		get
		{
			return subscriptionType == SubscriptionItemType.Week && LLStoreManager.IsSubscriptionTrial(base.ProductID);
		}
	}

	public override void PurchaseComplete(LLTransactionState transactionState, LLPurchaseValidationState validationState)
	{
		if (IsTrial || transactionState == LLTransactionState.Purchased)
		{
		}
		TriggerPurchasedEvent();
		if (OnSubscriptionActive != null)
		{
			OnSubscriptionActive();
		}
	}
}
