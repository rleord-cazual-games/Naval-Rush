using System.Collections;
using UnityEngine;

namespace PinataMasters
{
	public class Weapon : MonoBehaviour
	{
		[Header("Parameters")]
		[SerializeField]
		private Shell prefabShell;

		[SerializeField]
		private float timeReload;

		[SerializeField]
		private uint sizeMagazine = 1u;

		[SerializeField]
		private float rateOfFire = 0.1f;

		[SerializeField]
		private float spray;

		[Header("Effects")]
		[SerializeField]
		private Effect shootEffect;

		[Header("Vibration")]
		[SerializeField]
		private VibrationType magazineVibrationType;

		[SerializeField]
		private VibrationType shellVibrationType;

		[Header("Sounds")]
		[SerializeField]
		private AudioClip shotClip;

		[SerializeField]
		private AudioClip magazineClip;

		[SerializeField]
		private AudioClip reloadClip;

		private bool isReady = true;

		private ObjectPool poolForObject;

		private WaitForSeconds fireRate;

		private WaitForSeconds reloadTime;

		public uint Damage { get; set; }

		public uint SizeMagazine
		{
			get
			{
				return sizeMagazine;
			}
		}

		private void Awake()
		{
			PoolManager instance = PoolManager.Instance;
			poolForObject = instance.PoolForObject(prefabShell.gameObject);
			fireRate = new WaitForSeconds(rateOfFire);
			reloadTime = new WaitForSeconds(timeReload);
		}

		public bool Fire()
		{
			if (!isReady)
			{
				return false;
			}
			isReady = false;
			StartCoroutine(Shot());
			return true;
		}

		private IEnumerator Shot()
		{
			EffectPlayer.Play(shootEffect, base.transform.position, base.transform);
			LLVibrationManager.PlayVibration(magazineVibrationType);
			PlaySound(magazineClip);
			PlaySound(shotClip);
			poolForObject.Pop(delegate(GameObject shell)
			{
				shell.GetComponent<Shell>().Init(base.transform.position, (base.transform.up * base.transform.localScale.x + new Vector3(Random.Range(0f - spray, spray), 0f, 0f)).normalized, Damage);
			});
			for (int i = 1; i < sizeMagazine; i++)
			{
				yield return fireRate;
				EffectPlayer.Play(shootEffect, base.transform.position, base.transform);
				LLVibrationManager.PlayVibration(shellVibrationType);
				PlaySound(shotClip);
				poolForObject.Pop(delegate(GameObject shell)
				{
					uint damage = (uint)Mathf.Floor((float)Damage / (float)sizeMagazine);
					shell.GetComponent<Shell>().Init(base.transform.position, (base.transform.up + new Vector3(Random.Range(0f - spray, spray), 0f, 0f)).normalized, damage);
				});
			}
			PlaySound(reloadClip);
			yield return reloadTime;
			isReady = true;
		}

		private void PlaySound(AudioClip audioClip)
		{
			if (audioClip != null)
			{
				AudioSource.PlayClipAtPoint(audioClip, Vector3.zero);
			}
		}
	}
}
