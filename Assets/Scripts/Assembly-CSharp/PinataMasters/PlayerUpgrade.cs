using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class PlayerUpgrade : MonoBehaviour
	{
		private const string FORMAT_DESC_SPEED = "+{0}%  SPEED";

		private const string FORMAT_DESC_OFFLINE_REWARD = "+{0}%  OFFLINE REFARD";

		private const string FORMAT_DESC_BONUS_COINS = "+{0}%  BONUS COINS";

		[Header("Content")]
		[SerializeField]
		private Text descSpeed;

		[SerializeField]
		private Button buttonSpeed;

		[SerializeField]
		private Text priceSpeed;

		[SerializeField]
		private Text descOfflineReward;

		[SerializeField]
		private Button buttonOfflineReward;

		[SerializeField]
		private Text priceOfflineReward;

		[SerializeField]
		private Text descBonusCoins;

		[SerializeField]
		private Button buttonBonusCoins;

		[SerializeField]
		private Text priceBonusCoins;

		[Header("Vibration")]
		[SerializeField]
		private VibrationType buttonClickVibrationType;

		private void Awake()
		{
			buttonSpeed.onClick.AddListener(ButtonSpeed);
			buttonOfflineReward.onClick.AddListener(ButtonOfflineReward);
			buttonBonusCoins.onClick.AddListener(ButtonBonusCoins);
			Player.OnChangeCoins += Refresh;
			Refresh();
		}

		private void OnDestroy()
		{
			Player.OnChangeCoins -= Refresh;
		}

		private void ButtonSpeed()
		{
			if (Player.TryRemoveCoins(Player.SpeedUpgradePrice()))
			{
				LLVibrationManager.PlayVibration(buttonClickVibrationType);
				Player.BuySpeedUpgrade();
				Refresh();
			}
		}

		private void ButtonOfflineReward()
		{
			if (Player.TryRemoveCoins(Player.OfflineRewardUpgradePrice()))
			{
				LLVibrationManager.PlayVibration(buttonClickVibrationType);
				Player.BuyOfflineRewardUpgrade();
				Refresh();
			}
		}

		private void ButtonBonusCoins()
		{
			if (Player.TryRemoveCoins(Player.BonusCoinsUpgradePrice()))
			{
				LLVibrationManager.PlayVibration(buttonClickVibrationType);
				Player.BuyBonusCoinsUpgrade();
				Refresh();
			}
		}

		private void Refresh()
		{
			descSpeed.text = string.Format("+{0}%  SPEED", Mathf.RoundToInt(Player.GetTextSpeed()));
			priceSpeed.text = Player.SpeedUpgradePrice().ToShortFormat();
			buttonSpeed.interactable = Player.Coins >= Player.SpeedUpgradePrice();
			buttonSpeed.GetComponent<MultiImageButton>().Interactable(Player.Coins >= Player.SpeedUpgradePrice());
			descOfflineReward.text = string.Format("+{0}%  OFFLINE REFARD", Player.GetTextBonusOfflineReward());
			priceOfflineReward.text = Player.OfflineRewardUpgradePrice().ToShortFormat();
			buttonOfflineReward.interactable = Player.Coins >= Player.OfflineRewardUpgradePrice();
			buttonOfflineReward.GetComponent<MultiImageButton>().Interactable(Player.Coins >= Player.OfflineRewardUpgradePrice());
			descBonusCoins.text = string.Format("+{0}%  BONUS COINS", Mathf.RoundToInt(Player.GetBonusCoins() * 100f));
			priceBonusCoins.text = Player.BonusCoinsUpgradePrice().ToShortFormat();
			buttonBonusCoins.interactable = Player.Coins >= Player.BonusCoinsUpgradePrice();
			buttonBonusCoins.GetComponent<MultiImageButton>().Interactable(Player.Coins >= Player.BonusCoinsUpgradePrice());
		}
	}
}
