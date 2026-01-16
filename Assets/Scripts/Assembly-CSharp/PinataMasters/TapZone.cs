using System;
using UnityEngine;

namespace PinataMasters
{
	[RequireComponent(typeof(Collider))]
	public class TapZone : MonoBehaviour
	{
		public static event Action OnTap;

		private void OnMouseDown()
		{
			TapZone.OnTap();
		}

		static TapZone()
		{
			TapZone.OnTap = delegate
			{
			};
		}
	}
}
