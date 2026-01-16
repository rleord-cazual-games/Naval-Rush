using System;
using UnityEngine;

namespace PinataMasters
{
	public class Unit<T> : MonoBehaviour where T : UnitResult
	{
		private Action<T> onHided;

		public virtual void Show(Action<T> onHided = null)
		{
			this.onHided = onHided ?? ((Action<T>)delegate
			{
			});
		}

		protected virtual void Hided(T result = null)
		{
			onHided(result);
		}
	}
}
