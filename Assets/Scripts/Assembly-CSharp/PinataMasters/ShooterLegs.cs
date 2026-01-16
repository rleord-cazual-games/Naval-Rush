using System;
using Spine.Unity;
using UnityEngine;

namespace PinataMasters
{
	public class ShooterLegs : MonoBehaviour
	{
		[SerializeField]
		private float border;

		[Header("Animation")]
		[SerializeField]
		private SkeletonAnimation legs;

		[SerializeField]
		[SpineAnimation("", "legs", true, false)]
		private string WALK_FORWARD;

		[SerializeField]
		[SpineAnimation("", "legs", true, false)]
		private string WALK_BACK;

		private float direction;

		private bool atLeft;

		public Transform Target { get; set; }

		public static event Action OnFlip;

		private void Start()
		{
			direction = 1f;
			atLeft = true;
			legs.AnimationState.SetAnimation(0, WALK_FORWARD, true);
		}

		private void Update()
		{
			Moving();
			TryFlip();
		}

		private void TryFlip()
		{
			if ((atLeft && GetTargetPosition().x < base.transform.position.x) || (!atLeft && GetTargetPosition().x > base.transform.position.x))
			{
				base.transform.localScale = new Vector3((!atLeft) ? 1f : (-1f), 1f, 1f);
				legs.AnimationState.SetAnimation(0, (!(legs.AnimationName == WALK_FORWARD)) ? WALK_FORWARD : WALK_BACK, true);
				atLeft = !atLeft;
				ShooterLegs.OnFlip();
			}
		}

		private void Moving()
		{
			float num = base.transform.position.x + direction * (float)PlayerConfig.Instance.Speed * Time.deltaTime;
			if (num > border || num < 0f - border)
			{
				direction *= -1f;
				legs.AnimationState.SetAnimation(0, (!(legs.AnimationName == WALK_FORWARD)) ? WALK_FORWARD : WALK_BACK, true);
				base.transform.position = new Vector3(Mathf.Clamp(base.transform.position.x, 0f - border, border), base.transform.position.y, base.transform.position.z);
			}
			base.transform.Translate(direction * Player.GetSpeed() * Time.deltaTime * Vector3.right);
		}

		public Vector3 GetTargetPosition()
		{
			return (!(Target != null)) ? Vector3.up : Target.position;
		}

		static ShooterLegs()
		{
			ShooterLegs.OnFlip = delegate
			{
			};
		}
	}
}
