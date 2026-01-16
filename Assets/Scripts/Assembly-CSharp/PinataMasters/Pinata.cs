using System;
using System.Collections;
using UnityEngine;

namespace PinataMasters
{
	[RequireComponent(typeof(Joint2D), typeof(Collider2D), typeof(Rigidbody2D))]
	public class Pinata : MonoBehaviour
	{
		[Header("Parameters")]
		[SerializeField]
		private uint maxHealth;

		[SerializeField]
		private Transform terget;

		[Header("Tweens")]
		[SerializeField]
		private TweenPosition appearTween;

		[SerializeField]
		private TweenPosition leaveTween;

		[Header("Effects")]
		[SerializeField]
		private Effect hitEffect;

		[SerializeField]
		private Effect destroyEffect;

		[Header("Vibration")]
		[SerializeField]
		private VibrationType hitVibrationType;

		[SerializeField]
		private VibrationType destroyVibrationType;

		[SerializeField]
		private VibrationType leaveVibrationType;

		[Header("Sounds")]
		[SerializeField]
		private AudioClip hitClip;

		[SerializeField]
		private AudioClip destroyClip;

		[SerializeField]
		private float delay;

		private SpringJoint2D joint;

		private TweenScale tweenScale;

		private CoinSpawner coinSpawner;

		private Rigidbody2D body;

		private uint health;

		private UILevel ui;

		public Action onBreak;

		public Transform Target
		{
			get
			{
				return terget;
			}
		}

		private void Awake()
		{
			tweenScale = GetComponent<TweenScale>();
			coinSpawner = GetComponent<CoinSpawner>();
			body = GetComponent<Rigidbody2D>();
			maxHealth = Levels.GetHealth(Player.Level);
			health = maxHealth;
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			Shell component = collision.GetComponent<Shell>();
			if ((bool)component)
			{
				LLVibrationManager.PlayVibration(hitVibrationType);
				EffectPlayer.Play(hitEffect, base.transform.position);
				if (hitClip != null)
				{
					AudioSource.PlayClipAtPoint(hitClip, Vector3.zero, 0.5f);
				}
				tweenScale.ResetTween();
				tweenScale.Play(true);
				body.AddForce(new Vector2(component.Direction.x / 3f, component.Direction.y) * component.Force, ForceMode2D.Impulse);
				if (health != 0)
				{
					coinSpawner.SpawnCoins(Player.GetWeaponCoins(), component.Damage, CoinSpawner.Type.Speed);
				}
				health = ((health >= component.Damage) ? (health - component.Damage) : 0u);
				ui.HealthPinata(health);
				if (health == 0)
				{
					GetComponent<Collider2D>().enabled = false;
					uint amount = Levels.CoinsBase + Levels.CoinsUpgrate * Player.Level;
					uint price = (uint)Mathf.RoundToInt((float)Levels.GetHealth(Player.Level) * Levels.FinishSpawn);
					coinSpawner.SpawnCoins(amount, price, CoinSpawner.Type.Time, Destroy);
					Sheduler.PlayCoroutine(PlayerSoundDestroy());
					onBreak();
					LLVibrationManager.PlayVibration(destroyVibrationType);
				}
			}
		}

		public void Init(Rigidbody2D anchor, Vector3 position, UILevel uiLevel, Action initOnBreak)
		{
			base.transform.SetParent(anchor.transform);
			base.transform.position = new Vector3(anchor.position.x, anchor.position.y + 1f, base.transform.position.z);
			appearTween.AddOnFinishedDelegate(HandleTweenCallback);
			appearTween.endPosition = new Vector3(position.x, position.y - anchor.transform.position.y, position.z);
			appearTween.ResetTween();
			appearTween.Play(true);
			joint = GetComponent<SpringJoint2D>();
			joint.connectedBody = anchor;
			joint.distance = anchor.transform.position.y - position.y;
			GetComponentInChildren<Rope>().Init(anchor.transform.position, base.transform.position);
			ui = uiLevel;
			ui.MaxHealthPinata(maxHealth);
			ui.HealthPinata(health);
			onBreak = initOnBreak;
		}

		public void Leave()
		{
			joint.enabled = false;
			leaveTween.AddOnFinishedDelegate(LeaveTweenCallback);
			leaveTween.beginPosition = base.transform.localPosition;
			leaveTween.endPosition = new Vector3(base.transform.position.x, 1f, base.transform.position.z);
			leaveTween.ResetTween();
			leaveTween.Play(true);
			tweenScale.ResetTween();
			tweenScale.Play(true);
			LLVibrationManager.PlayVibration(leaveVibrationType);
		}

		private void Destroy()
		{
			EffectPlayer.Play(destroyEffect, base.transform.position);
			UnityEngine.Object.Destroy(base.gameObject);
		}

		private void HandleTweenCallback(ITweener tw)
		{
			joint.enabled = true;
			tweenScale.ResetTween();
			tweenScale.Play(true);
		}

		private void LeaveTweenCallback(ITweener tw)
		{
			base.gameObject.SetActive(false);
		}

		private IEnumerator PlayerSoundDestroy()
		{
			yield return new WaitForSeconds(delay);
			if (destroyClip != null)
			{
				AudioSource.PlayClipAtPoint(destroyClip, Vector3.zero);
			}
		}
	}
}
