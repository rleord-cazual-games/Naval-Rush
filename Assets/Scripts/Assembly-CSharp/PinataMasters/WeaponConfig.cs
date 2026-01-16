using System;
using UnityEngine;

namespace PinataMasters
{
	[Serializable]
	public struct WeaponConfig
	{
		public TypeWeapon Type;

		public Sprite Sprite;

		public Weapon Prefab;

		public uint Price;

		public uint AmmoBase;

		public uint AmmoUpgrade;

		public uint AmmoUpgradePrice;

		public uint DamageBase;

		public uint DamageUpgrade;

		public uint DamageUpgradePrice;

		public uint CoinsBase;

		public uint CoinsUpgrate;
	}
}
