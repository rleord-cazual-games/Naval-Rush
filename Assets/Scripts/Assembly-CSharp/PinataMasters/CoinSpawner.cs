using System;
using System.Collections;
using UnityEngine;

namespace PinataMasters
{
	public class CoinSpawner : MonoBehaviour
	{
		public enum Type
		{
			Speed = 0,
			Time = 1
		}

		[SerializeField]
		private Coin coinPrefab;

		[SerializeField]
		private float minSpawnAngle = 30f;

		[SerializeField]
		private float maxSpawnAngle = -30f;

		[SerializeField]
		private float spawnImpulse = 1f;

		[SerializeField]
		private uint coinsPerSecond = 10u;

		[SerializeField]
		private float time;

		[SerializeField]
		private Rect spawnRect;

		private ObjectPool poolForObject;

		private string coinsCount = "1";

		private void Awake()
		{
			CustomGUI.OnDebugGUI += DebugGUI;
			PoolManager instance = PoolManager.Instance;
			poolForObject = instance.PoolForObject(coinPrefab.gameObject);
		}

		private void OnDestroy()
		{
			CustomGUI.OnDebugGUI -= DebugGUI;
		}

		public void SpawnCoins(uint amount, uint price, Type type, Action callback = null)
		{
			StartCoroutine(Spawn(amount, price, type, callback ?? ((Action)delegate
			{
			})));
		}

		private IEnumerator Spawn(uint amount, uint price, Type type, Action callback)
		{
			uint naminal = 0u;
			float speed = 0f;
			if (type == Type.Speed)
			{
				amount = (uint)Mathf.Min((int)amount, 100);
				speed = coinsPerSecond;
			}
			else
			{
				amount = (uint)Mathf.Min(Mathf.RoundToInt(100f * time), amount);
				speed = Mathf.RoundToInt((float)amount / time);
			}
			naminal = (uint)Mathf.Max(Mathf.FloorToInt((float)price / (float)amount), 1);
			uint coins = 0u;
			while (amount != 0)
			{
				coins = (uint)Mathf.Max((uint)Mathf.Round(speed * Time.deltaTime), 1f);
				coins = ((amount >= coins) ? coins : amount);
				amount -= coins;
				for (int i = 0; i < coins; i++)
				{
					poolForObject.Pop(delegate(GameObject coin)
					{
						coin.transform.position = new Vector3(base.transform.position.x + spawnRect.position.x + UnityEngine.Random.Range(0f, spawnRect.width), base.transform.position.y + spawnRect.position.y + UnityEngine.Random.Range(0f, spawnRect.height), coinPrefab.transform.position.z);
						Vector3 vector = Quaternion.AngleAxis(UnityEngine.Random.Range(minSpawnAngle, maxSpawnAngle), Vector3.forward) * Vector3.up;
						coin.GetComponent<Rigidbody2D>().AddForce(vector * spawnImpulse, ForceMode2D.Impulse);
						coin.GetComponent<Coin>().Init(naminal);
					});
				}
				yield return null;
			}
			callback();
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.red;
			Vector2 vector = base.transform.position;
			Gizmos.DrawLine(vector + new Vector2(spawnRect.xMin, spawnRect.yMin), vector + new Vector2(spawnRect.xMax, spawnRect.yMin));
			Gizmos.DrawLine(vector + new Vector2(spawnRect.xMax, spawnRect.yMin), vector + new Vector2(spawnRect.xMax, spawnRect.yMax));
			Gizmos.DrawLine(vector + new Vector2(spawnRect.xMax, spawnRect.yMax), vector + new Vector2(spawnRect.xMin, spawnRect.yMax));
			Gizmos.DrawLine(vector + new Vector2(spawnRect.xMin, spawnRect.yMax), vector + new Vector2(spawnRect.xMin, spawnRect.yMin));
			Vector2 vector2 = new Vector2(vector.x + spawnRect.xMin, vector.y + spawnRect.yMin);
			Gizmos.DrawLine(vector2, vector2 + (Vector2)(Quaternion.AngleAxis(minSpawnAngle, Vector3.forward) * Vector3.up * 2f));
			Vector2 vector3 = new Vector2(vector.x + spawnRect.xMax, vector.y + spawnRect.yMin);
			Gizmos.DrawLine(vector3, vector3 + (Vector2)(Quaternion.AngleAxis(maxSpawnAngle, Vector3.forward) * Vector3.up * 2f));
		}

		private void DebugGUI()
		{
			coinsCount = GUI.TextArea(new Rect(300f, 700f, 200f, 200f), coinsCount, 100);
			if (GUI.Button(new Rect(100f, 700f, 200f, 200f), "SpawnCoins"))
			{
				SpawnCoins(uint.Parse(coinsCount), 1u, Type.Time);
			}
		}
	}
}
