using System;
using System.Collections;
using UnityEngine;

namespace PinataMasters
{
	public class Coin : MonoBehaviour
	{
		[Header("Parameters")]
		[SerializeField]
		private float rotationsPerSecond = 1f;

		[SerializeField]
		private float scaleIncrease;

		[SerializeField]
		private float lifeTime = 3f;

		[Header("Effects")]
		[SerializeField]
		private Effect destroyEffect;

		[Header("Sounds")]
		[SerializeField]
		private AudioClip collectClip;

		[Header("Vibration")]
		[SerializeField]
		private VibrationType destroyVibrationType;

		private float angle;

		private TweenScale tweenScale;

		private Vector3 defaultScale;

		public uint Price { get; private set; }

		public static event Action OnCoinSpawn;

		public static event Action OnCoinDestroy;

		private void Awake()
		{
			tweenScale = GetComponent<TweenScale>();
			tweenScale.BeginScale = base.transform.localScale;
			defaultScale = base.transform.localScale;
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			if ((bool)collision.GetComponent<Shooter>())
			{
				LLVibrationManager.PlayVibration(destroyVibrationType);
				EffectPlayer.Play(destroyEffect, base.transform.position);
				if (collectClip != null)
				{
					AudioSource.PlayClipAtPoint(collectClip, Vector3.zero, 0.3f);
				}
				Coin.OnCoinDestroy();
				base.gameObject.ReturnToPool();
			}
		}

		private void OnCollisionEnter2D(Collision2D collision)
		{
			switch (collision.gameObject.tag)
			{
			case "Wall":
				tweenScale.ResetTween();
				tweenScale.BeginScale = defaultScale;
				tweenScale.EndScale = new Vector3(defaultScale.x - scaleIncrease, defaultScale.y + scaleIncrease, defaultScale.z);
				tweenScale.Play(true);
				break;
			case "Floor":
				tweenScale.ResetTween();
				tweenScale.BeginScale = defaultScale;
				tweenScale.EndScale = new Vector3(defaultScale.x + scaleIncrease, defaultScale.y - scaleIncrease, defaultScale.z);
				tweenScale.Play(true);
				break;
			}
		}

		private void Update()
		{
			angle += 360f * Time.deltaTime * rotationsPerSecond;
			base.transform.localEulerAngles = new Vector3(0f, angle, 0f);
		}

		public void Init(uint price)
		{
			Price = price;
			Coin.OnCoinSpawn();
			StartCoroutine(Destroy());
		}

		private IEnumerator Destroy()
		{
			yield return new WaitForSeconds(lifeTime);
			Coin.OnCoinDestroy();
			base.gameObject.ReturnToPool();
		}
	}
}
