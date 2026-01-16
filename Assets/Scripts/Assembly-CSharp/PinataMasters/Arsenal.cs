using System;
using UnityEngine;

namespace PinataMasters
{
	[CreateAssetMenu]
	public class Arsenal : ScriptableObject
	{
		private const string PATH_RESOURCES = "Game/Arsenal";

		private static Arsenal instance;

		[SerializeField]
		private WeaponConfig[] weapons;

		private static Arsenal Instance
		{
			get
			{
				instance = instance ?? ((Arsenal)Resources.Load("Game/Arsenal"));
				return instance;
			}
		}

		public static WeaponConfig Get(TypeWeapon type)
		{
			return Array.Find(Instance.weapons, (WeaponConfig w) => w.Type == type);
		}

		public static WeaponConfig[] GetAll()
		{
			return Instance.weapons;
		}
	}
}
