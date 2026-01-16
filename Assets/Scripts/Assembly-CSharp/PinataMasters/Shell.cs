using System;
using UnityEngine;

namespace PinataMasters
{
	public class Shell : MonoBehaviour
	{
		[Header("Parameters")]
		[SerializeField]
		private float speed = 1f;

		[SerializeField]
		private float force = 1f;

		[SerializeField]
		private float rotationsPerSecond;

		[SerializeField]
		private float acceleration;

		[Header("Sprite")]
		[SerializeField]
		private GameObject sprite;

		[Header("Effects")]
		[SerializeField]
		private TrailRenderer trail;

		[SerializeField]
		private Effect destroyEffect;

		[Header("Effects")]
		[SerializeField]
		private VibrationType destroyVibrationType;

		private Vector3 direction;

		private float angle;

		private float currentSpeed;

		public uint Damage { get; private set; }

		public float Force
		{
			get
			{
				return force;
			}
		}

		public Vector3 Direction
		{
			get
			{
				return direction;
			}
		}

		public static event Action OnShellSpawn;

		public static event Action OnShellDestroy;

		private void Update()
		{
			base.transform.Translate(direction * Time.deltaTime * currentSpeed);
			currentSpeed += acceleration * Time.deltaTime;
			if (!Mathf.Approximately(rotationsPerSecond, 0f))
			{
				angle += 360f * Time.deltaTime * rotationsPerSecond;
				sprite.transform.localEulerAngles = new Vector3(0f, 0f, angle);
			}
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			Shell.OnShellDestroy();
			LLVibrationManager.PlayVibration(destroyVibrationType);
			EffectPlayer.Play(destroyEffect, base.transform.position);
			base.gameObject.ReturnToPool();
		}

		public void Init(Vector3 position, Vector3 initDirection, uint damage)
		{
			Shell.OnShellSpawn();
			if (trail != null)
			{
				trail.Clear();
			}
			currentSpeed = speed;
			sprite.transform.localEulerAngles = new Vector3(0f, 0f, Vector2.Angle(initDirection, Vector2.up) * (0f - Mathf.Sign(initDirection.x)));
			base.transform.position = position;
			direction = initDirection;
			Damage = damage;
		}
	}
}
