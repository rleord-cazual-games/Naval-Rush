using System;
using UnityEngine;

namespace PinataMasters
{
	public class Shooter : MonoBehaviour
	{
		[SerializeField]
		private ShooterBody shooterBody;

		[SerializeField]
		private ShooterLegs shooterLegs;

		private uint coins;

		private UILevel ui;

		private void OnTriggerEnter2D(Collider2D other)
		{
			Coin component = other.GetComponent<Coin>();
			if ((bool)component)
			{
				coins += component.Price;
				ui.Coins(coins);
			}
		}

		public void Init(UILevel uiLevel, Action InitOnOutOfAmmo)
		{
			ui = uiLevel;
			shooterBody.Init(uiLevel, InitOnOutOfAmmo);
		}

		public void StartLevel(Transform initTarget)
		{
			shooterLegs.Target = initTarget;
			coins = 0u;
			ui.Coins(coins);
			shooterBody.StartLevel(initTarget);
		}

		public uint Coins()
		{
			return coins;
		}

		public void FinishLevel()
		{
			shooterBody.FinishLevel();
		}

		internal void Lock(bool value)
		{
			shooterBody.Lock(value);
		}
	}
}
