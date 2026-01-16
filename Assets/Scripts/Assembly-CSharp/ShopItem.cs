using System;
using UnityEngine;

public class ShopItem : MonoBehaviour
{
	[SerializeField]
	private ShopItemType type;

	[SerializeField]
	private string shopItemID;

	[SerializeField]
	private int priceTier;

	[SerializeField]
	private bool isExcludedFromStore;

	[SerializeField]
	private bool isConsumable;

	public ShopItemType Type
	{
		get
		{
			return type;
		}
	}

	public bool IsConsumable
	{
		get
		{
			return isConsumable;
		}
	}

	public bool IsDataReceived { get; set; }

	public string ShopItemID
	{
		get
		{
			return (shopItemID == null) ? string.Empty : shopItemID;
		}
	}

	public string ProductID
	{
		get
		{
			return BundlePrefix.PrefixInAppPurchaseID() + ShopItemID;
		}
	}

	public bool Bought
	{
		get
		{
			return CustomPlayerPrefs.GetInt(ProductID, 0) != 0;
		}
	}

	public bool IsExcludeProductID
	{
		get
		{
			return isExcludedFromStore;
		}
	}

	public string PriceString
	{
		get
		{
			string text = null;
			if (IsDataReceived)
			{
				return LLStoreManager.LocalizedPriceProduct(ProductID);
			}
			return string.Empty;
		}
	}

	public virtual bool CanBuy
	{
		get
		{
			bool flag = true;
			return SingletonMonoBehaviour<ShopManager>.Instance.CanMakePurchase() && IsDataReceived;
		}
	}

	public float USDPrice
	{
		get
		{
			return ConvertTierToUSD(priceTier);
		}
	}

	public string RealPrice
	{
		get
		{
			string text = LLStoreManager.RealPriceProduct(ProductID);
			return (text != null) ? text : string.Empty;
		}
	}

	public string PriceCurrencyCode
	{
		get
		{
			string text = LLStoreManager.PriceCurrencyCodeProduct(ProductID);
			return (text != null) ? text : string.Empty;
		}
	}

	public string CountryCode
	{
		get
		{
			string text = LLStoreManager.CountryCodeProduct(ProductID);
			return text ?? string.Empty;
		}
	}

	public static event Action<ShopItem> OnItemPurchasedStatic;

	public event Action<ShopItem> OnItemPurchased;

	public event Action<ShopItem> OnItemPurchaseFailed;

	public event Action<ShopItem> OnPriceChanged;

	public bool TryBuy()
	{
		if (CanBuy)
		{
			SingletonMonoBehaviour<ShopManager>.Instance.PurchaseProduct(this);
			return true;
		}
		return false;
	}

	public virtual void PurchaseComplete(LLTransactionState transactionState, LLPurchaseValidationState validationState)
	{
		if (!Bought)
		{
			OpenShopItem();
			if (this.OnItemPurchased != null)
			{
				this.OnItemPurchased(this);
			}
			if (ShopItem.OnItemPurchasedStatic != null)
			{
				ShopItem.OnItemPurchasedStatic(this);
			}
			if (transactionState != LLTransactionState.Purchased)
			{
			}
		}
	}

	public virtual void PurchaseFailed()
	{
		if (this.OnItemPurchaseFailed != null)
		{
			this.OnItemPurchaseFailed(this);
		}
	}

	public virtual void UpdatePrice()
	{
		if (this.OnPriceChanged != null)
		{
			this.OnPriceChanged(this);
		}
	}

	protected virtual void OpenShopItem()
	{
		CustomPlayerPrefs.SetInt(ProductID, 1);
	}

	protected void TriggerPurchasedEvent()
	{
		if (this.OnItemPurchased != null)
		{
			this.OnItemPurchased(this);
		}
	}

	private float ConvertTierToUSD(int priceTier)
	{
		float num = 0.01f;
		if (priceTier <= 0)
		{
			num = 0.01f;
		}
		else if (priceTier <= 50)
		{
			num = priceTier;
		}
		else
		{
			switch (priceTier)
			{
			case 51:
				num = 55f;
				break;
			case 52:
				num = 60f;
				break;
			case 53:
				num = 65f;
				break;
			case 54:
				num = 70f;
				break;
			case 55:
				num = 75f;
				break;
			case 56:
				num = 80f;
				break;
			case 57:
				num = 85f;
				break;
			case 58:
				num = 90f;
				break;
			case 59:
				num = 95f;
				break;
			case 60:
				num = 100f;
				break;
			case 61:
				num = 110f;
				break;
			case 62:
				num = 120f;
				break;
			case 63:
				num = 125f;
				break;
			case 64:
				num = 130f;
				break;
			case 65:
				num = 140f;
				break;
			case 66:
				num = 150f;
				break;
			case 67:
				num = 160f;
				break;
			case 68:
				num = 170f;
				break;
			case 69:
				num = 175f;
				break;
			case 70:
				num = 180f;
				break;
			case 71:
				num = 190f;
				break;
			case 72:
				num = 200f;
				break;
			case 73:
				num = 210f;
				break;
			case 74:
				num = 220f;
				break;
			case 75:
				num = 230f;
				break;
			case 77:
				num = 240f;
				break;
			case 78:
				num = 250f;
				break;
			case 79:
				num = 300f;
				break;
			case 80:
				num = 400f;
				break;
			case 81:
				num = 450f;
				break;
			case 82:
				num = 500f;
				break;
			case 83:
				num = 600f;
				break;
			case 84:
				num = 700f;
				break;
			case 85:
				num = 800f;
				break;
			case 86:
				num = 900f;
				break;
			case 87:
				num = 1000f;
				break;
			}
		}
		return num - 0.01f;
	}
}
