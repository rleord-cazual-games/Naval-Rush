using UnityEngine;

namespace PinataMasters
{
	public static class EffectPlayer
	{
		private static ObjectPool poolForObject;

		private static PoolManager poolManager;

		static EffectPlayer()
		{
			poolManager = PoolManager.Instance;
		}

		public static void Play(Effect effect, Vector3 position, Transform parent = null)
		{
			if (effect == null)
			{
				return;
			}
			poolForObject = poolManager.PoolForObject(effect.gameObject);
			poolForObject.Pop(delegate(GameObject playingEffect)
			{
				if (parent != null)
				{
					playingEffect.transform.localRotation = parent.transform.rotation;
				}
				playingEffect.transform.parent = parent;
				playingEffect.GetComponent<Effect>().Play(position);
			});
		}
	}
}
