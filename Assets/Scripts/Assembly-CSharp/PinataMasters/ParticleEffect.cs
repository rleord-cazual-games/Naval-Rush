using System.Collections;
using UnityEngine;

namespace PinataMasters
{
	public class ParticleEffect : Effect
	{
		[SerializeField]
		private ParticleSystem effect;

		public override void Play(Vector3 position)
		{
			base.transform.position = position;
			effect.Play(true);
			StartCoroutine(StopParticleEffect());
		}

		private IEnumerator StopParticleEffect()
		{
			yield return new WaitForSeconds(effect.main.duration);
			Stop();
		}
	}
}
