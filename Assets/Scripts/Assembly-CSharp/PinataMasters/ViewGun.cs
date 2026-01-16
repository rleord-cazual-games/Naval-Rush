using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class ViewGun : MonoBehaviour
	{
		[SerializeField]
		private Image gunImage;

		[SerializeField]
		private Button gunButton;

		[SerializeField]
		private Image select;

		[Header("Buy")]
		[SerializeField]
		private RectTransform buyFrame;

		[SerializeField]
		private Button buyButton;

		[SerializeField]
		private Text buyText;

		[Header("Upgrade")]
		[SerializeField]
		private RectTransform upgradeFrame;

		[SerializeField]
		private Text currentDamageText;

		[SerializeField]
		private Button upgradeDamageButton;

		[SerializeField]
		private Text upgradePriceDamageText;

		[SerializeField]
		private Text currentAmmoText;

		[SerializeField]
		private Button upgradeAmmoButton;

		[SerializeField]
		private Text upgradePriceAmmoText;

		[Header("Vibration")]
		[SerializeField]
		private VibrationType buttonClickVibrationType;

		private WeaponConfig config;

		private void Awake()
		{
			buyButton.onClick.AddListener(OnClickBuy);
			upgradeAmmoButton.onClick.AddListener(OnUpgradeAmmo);
			upgradeDamageButton.onClick.AddListener(OnUpgradeDamage);
			gunButton.onClick.AddListener(OnSelect);
			Player.OnChangeCoins += Refresh;
			Player.OnChangeWeapon += OnChangeWeapon;
		}

		private void OnDestroy()
		{
			Player.OnChangeCoins -= Refresh;
			Player.OnChangeWeapon -= OnChangeWeapon;
		}

		public void Init(TypeWeapon weapon)
		{
			config = Arsenal.Get(weapon);
			Refresh();
		}

		public void OnChangeWeapon()
		{
			select.enabled = Player.CurrentWeapon == config.Type;
		}

		private void Refresh()
		{
			WeaponProgress progress = Player.GetProgress(config.Type);
			gunImage.sprite = config.Sprite;
			gunImage.SetNativeSize();
			select.enabled = Player.CurrentWeapon == config.Type;
			if (!progress.Buy)
			{
				gunButton.interactable = false;
				buyFrame.gameObject.SetActive(true);
				upgradeFrame.gameObject.SetActive(false);
				buyText.text = config.Price.ToShortFormat();
				buyButton.interactable = Player.Coins >= config.Price;
				buyButton.GetComponent<MultiImageButton>().Interactable(Player.Coins >= config.Price);
			}
			else
			{
				gunButton.interactable = true;
				buyFrame.gameObject.SetActive(false);
				upgradeFrame.gameObject.SetActive(true);
				currentAmmoText.text = ((config.AmmoBase + progress.AmmoLevel * config.AmmoUpgrade) * config.Prefab.SizeMagazine).ToString();
				upgradeAmmoButton.interactable = Player.Coins >= Player.GetAmmoUpgradePrice(config, progress);
				upgradeAmmoButton.GetComponent<MultiImageButton>().Interactable(Player.Coins >= Player.GetAmmoUpgradePrice(config, progress));
				upgradePriceAmmoText.text = Player.GetAmmoUpgradePrice(config, progress).ToShortFormat();
				currentDamageText.text = (config.DamageBase + progress.DamageLevel * config.DamageUpgrade).ToString();
				upgradeDamageButton.interactable = Player.Coins >= Player.GetDamageUpgradePrice(config, progress);
				upgradeDamageButton.GetComponent<MultiImageButton>().Interactable(Player.Coins >= Player.GetDamageUpgradePrice(config, progress));
				upgradePriceDamageText.text = Player.GetDamageUpgradePrice(config, progress).ToShortFormat();
			}
		}

		private void OnClickBuy()
		{
			if (Player.TryRemoveCoins(config.Price))
			{
				LLVibrationManager.PlayVibration(buttonClickVibrationType);
				Player.BuyWeapon(config.Type);
				Player.SelectWeapon(config.Type);
				Refresh();
			}
		}

		private void OnUpgradeAmmo()
		{
			WeaponProgress progress = Player.GetProgress(config.Type);
			if (Player.TryRemoveCoins(Player.GetAmmoUpgradePrice(config, progress)))
			{
				LLVibrationManager.PlayVibration(buttonClickVibrationType);
				Player.BuyAmmoUpgrade(config.Type);
				Refresh();
			}
		}

		private void OnUpgradeDamage()
		{
			WeaponProgress progress = Player.GetProgress(config.Type);
			if (Player.TryRemoveCoins(Player.GetDamageUpgradePrice(config, progress)))
			{
				LLVibrationManager.PlayVibration(buttonClickVibrationType);
				Player.BuyDamageUpgrade(config.Type);
				Refresh();
			}
		}

		private void OnSelect()
		{
			Player.SelectWeapon(config.Type);
		}
	}
}
