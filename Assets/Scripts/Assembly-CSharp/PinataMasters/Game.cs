using System;
using UnityEngine;

namespace PinataMasters
{
	public class Game : MonoBehaviour
	{
		private const string FIRST_START = "first_start";

		[SerializeField]
		private UISubscriptionStart startSubscriptionPopUp;

		private SceneArena sceneArena;

		private ScenePlayer scenePlayer;

		private UIDailyGift dailyGiftPopUp;

		private UIOfflineReward offlineRewardPopUp;

		private UINoADS noADSPopUp;

		private UISubscriptionFoolish foolishSubscriptionPopUp;

		[Button]
		[SerializeField]
		private string resetPrefs = "ResetPrefs";

		private void Awake()
		{
			Application.targetFrameRate = 60;
			QualitySettings.vSyncCount = 0;
			Input.multiTouchEnabled = false;
			LLVibrationManager.Initialize();
			LLVibrationManager.IsVibrationEnabled = Settings.IsVibrationEnable;
			LLFirebaseManager.SetUserConsent(true);
			LLFirebaseManager.Initialize();
			LLAppsflyerManager.SetUserConsent(true);
			LLAppsflyerManager.Initialize();
			noADSPopUp = GetComponentInChildren<UINoADS>(true);
			IronSource.Init(noADSPopUp);
			NotificationManager.Init();
			CustomGUI.OnDebugGUI += DebugGUI;
			AudioListener.pause = !Settings.IsSoundEnable;
			sceneArena = GetComponentInChildren<SceneArena>(true);
			scenePlayer = GetComponentInChildren<ScenePlayer>(true);
			dailyGiftPopUp = GetComponentInChildren<UIDailyGift>(true);
			offlineRewardPopUp = GetComponentInChildren<UIOfflineReward>(true);
			foolishSubscriptionPopUp = GetComponentInChildren<UISubscriptionFoolish>(true);
			LLApplicationStateRegister.Initialize();
			LLApplicationStateRegister.OnApplicationEnteredBackground += TryShowFoolishPopUP;
		}

		private void Start()
		{
			if (CustomPlayerPrefs.GetBool("first_start", true))
			{
				if (Application.internetReachability != NetworkReachability.NotReachable && !SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
				{
					UISubscriptionStart uISubscriptionStart = UnityEngine.Object.Instantiate(startSubscriptionPopUp);
					uISubscriptionStart.Show(delegate
					{
						PlayArena();
						CustomPlayerPrefs.SetBool("first_start", false);
					});
				}
				else
				{
					PlayArena();
				}
				return;
			}
			ShowShowFoolishPop(delegate
			{
				ShowDailyGift(delegate
				{
					ShowOfflineRewardPopUp(delegate
					{
						ShowScenePlayer(false);
					});
				});
			});
		}

		private void ShowShowFoolishPop(Action onHided)
		{
			if (foolishSubscriptionPopUp.IsPopUpAvailabe && !startSubscriptionPopUp.IsPopUpShowing && !scenePlayer.IsSmartPopUpShowing && Application.internetReachability != NetworkReachability.NotReachable)
			{
				foolishSubscriptionPopUp.Show(delegate
				{
					onHided();
				});
			}
			else
			{
				onHided();
			}
		}

		private void OnDestroy()
		{
			CustomGUI.OnDebugGUI -= DebugGUI;
			LLApplicationStateRegister.OnApplicationEnteredBackground -= TryShowFoolishPopUP;
		}

		private void TryShowFoolishPopUP(bool isEnteredBackground)
		{
			if (!isEnteredBackground && !CustomPlayerPrefs.GetBool("first_start", true) && foolishSubscriptionPopUp.IsPopUpAvailabe && !startSubscriptionPopUp.IsPopUpShowing && !scenePlayer.IsSmartPopUpShowing && Application.internetReachability != NetworkReachability.NotReachable)
			{
				sceneArena.Lock(true);
				foolishSubscriptionPopUp.Show(delegate
				{
					sceneArena.Lock(false);
				});
			}
		}

		private void ShowDailyGift(Action onHided)
		{
			if (DailyGifts.IsGiftAvailable)
			{
				dailyGiftPopUp.Show(delegate
				{
					onHided();
				});
			}
			else
			{
				onHided();
			}
		}

		private void ShowOfflineRewardPopUp(Action onHided)
		{
			if (!SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive)
			{
				IronSource.ShowBanner();
			}
			if (OfflineReward.OfflineCoinsBank != 0)
			{
				offlineRewardPopUp.Show(OfflineReward.OfflineCoinsBank, onHided);
			}
			else
			{
				onHided();
			}
		}

		private void PlayArena()
		{
			sceneArena.Play(ShowScenePlayer);
		}

		private void ShowScenePlayer(bool win)
		{
			if (win && Player.Level != 0 && Player.Level % 3 == 0 && !SingletonMonoBehaviour<SubscriptionManager>.Instance.IsSubscriptionActive && Application.internetReachability != NetworkReachability.NotReachable)
			{
				foolishSubscriptionPopUp.Show();
			}
			scenePlayer.Show(PlayArena);
		}

		private void ResetPrefs()
		{
			CustomPlayerPrefs.DeleteAll();
		}

		private void DebugGUI()
		{
			if (GUI.Button(new Rect(100f, 500f, 200f, 200f), "Reset Prefs"))
			{
				CustomPlayerPrefs.DeleteAll();
				Application.Quit();
			}
			if (GUI.Button(new Rect(300f, 500f, 200f, 200f), "Unlock Weapon"))
			{
				WeaponConfig[] all = Arsenal.GetAll();
				for (int i = 0; i < all.Length; i++)
				{
					WeaponConfig weaponConfig = all[i];
					Player.BuyWeapon(weaponConfig.Type);
				}
				Player.AddCoins(0u);
			}
			if (GUI.Button(new Rect(500f, 500f, 200f, 200f), "Add Gold"))
			{
				Player.AddCoins(999999999u);
			}
		}
	}
}
