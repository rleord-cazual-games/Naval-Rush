using System;
using System.Collections;
using UnityEngine;

namespace PinataMasters
{
	public class Arena : MonoBehaviour
	{
		public struct Result
		{
			public bool Win;

			public uint Coins;
		}

		private enum State
		{
			Playing = 0,
			OutOfAmmo = 1,
			Win = 2,
			Lose = 3
		}

		[SerializeField]
		private Rigidbody2D anchor;

		[SerializeField]
		private Transform placePinata;

		private State state;

		private int coinsCount;

		private int shellCount;

		private Pinata pinata;

		private Shooter shooter;

		private GameObject back;

		private UILevel uiLevel;

		private Action<Result> onFinish;

		private void Awake()
		{
			shooter = GetComponentInChildren<Shooter>();
			back = UnityEngine.Object.Instantiate(Levels.Get(Player.Level).PrefabBack, base.transform);
			Coin.OnCoinSpawn += OnCoinSpawn;
			Coin.OnCoinDestroy += OnCoinDestroy;
			Shell.OnShellSpawn += OnShellSpawn;
			Shell.OnShellDestroy += OnShellDestroy;
		}

		private void OnDestroy()
		{
			Coin.OnCoinSpawn -= OnCoinSpawn;
			Coin.OnCoinDestroy -= OnCoinDestroy;
			Shell.OnShellSpawn -= OnShellSpawn;
			Shell.OnShellDestroy -= OnShellDestroy;
		}

		public void Lock(bool value)
		{
			shooter.Lock(value);
		}

		public void Init(UILevel initUILevel)
		{
			uiLevel = initUILevel;
			shooter.Init(uiLevel, OnOutOfAmmo);
		}

		public void Play(Action<Result> onFinishCallback)
		{
			if ((bool)pinata)
			{
				UnityEngine.Object.Destroy(pinata.gameObject);
			}
			UnityEngine.Object.Destroy(back);
			LevelConfig levelConfig = Levels.Get(Player.Level);
			back = UnityEngine.Object.Instantiate(levelConfig.PrefabBack, base.transform);
			pinata = UnityEngine.Object.Instantiate(levelConfig.PrefabPinata);
			pinata.Init(anchor, placePinata.position, uiLevel, OnBreakPinata);
			shooter.StartLevel(pinata.Target);
			onFinish = onFinishCallback;
		}

		private void OnOutOfAmmo()
		{
			if (state != State.Win)
			{
				state = State.OutOfAmmo;
			}
		}

		private void OnBreakPinata()
		{
			state = State.Win;
		}

		private void FinishLevel(bool win)
		{
			onFinish(new Result
			{
				Win = win,
				Coins = shooter.Coins()
			});
			state = State.Playing;
		}

		private IEnumerator LoseCheck()
		{
			shooter.FinishLevel();
			yield return null;
			if (state == State.OutOfAmmo)
			{
				state = State.Lose;
				pinata.Leave();
				if (coinsCount == 0)
				{
					FinishLevel(false);
				}
			}
		}

		private void OnCoinSpawn()
		{
			coinsCount++;
		}

		private void OnCoinDestroy()
		{
			coinsCount--;
			if (state != State.Playing && state != State.OutOfAmmo && coinsCount == 0)
			{
				shooter.FinishLevel();
				FinishLevel(state == State.Win);
			}
		}

		private void OnShellSpawn()
		{
			shellCount++;
		}

		private void OnShellDestroy()
		{
			shellCount--;
			if (state == State.OutOfAmmo && shellCount == 0)
			{
				StartCoroutine(LoseCheck());
			}
		}
	}
}
