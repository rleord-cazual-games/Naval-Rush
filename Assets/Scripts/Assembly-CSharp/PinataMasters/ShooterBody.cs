using System;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace PinataMasters
{
	public class ShooterBody : MonoBehaviour
	{
		private Action onOutOfAmmo;

		private const int WALK_INDEX = 0;

		private const int AIM_INDEX = 1;

		private const int FIREARMSHOT_INDEX = 2;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinAK;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinPickaxe;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinBatarang;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinHummer;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinKatana;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinLightSword;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinPistol;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinScar;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinSaw;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinShotgun;

		[SerializeField]
		[SpineSkin("", "", true, false)]
		private string skinUzi;

		[Header("Animation")]
		[SerializeField]
		private SkeletonAnimation body;

		[SerializeField]
		[SpineAnimation("", "body", true, false)]
		private string walkBody;

		[SerializeField]
		[SpineAnimation("", "body", true, false)]
		private string aimShoulder;

		[SerializeField]
		[SpineAnimation("", "body", true, false)]
		private string shotFirearms;

		[SerializeField]
		[SpineAnimation("", "body", true, false)]
		private string aimArm;

		[SerializeField]
		[SpineAnimation("", "body", true, false)]
		private string aimHead;

		[SerializeField]
		[SpineAnimation("", "body", true, false)]
		private string shotThrowing;

		[Header("Bones")]
		[SerializeField]
		private Transform boneShoulder;

		[SerializeField]
		private Transform boneArm;

		[SerializeField]
		private Transform boneHead;

		private string currentAimAnimation;

		private TrackEntry tracker;

		private UILevel ui;

		private Weapon currentWeapon;

		private uint ammo;

		private Transform target;

		private void Awake()
		{
		}

		private void Start()
		{
			SetWeapon();
			body.AnimationState.SetAnimation(0, walkBody, true);
			Player.OnChangeWeapon += SetWeapon;
		}

		private void OnDestroy()
		{
			Player.OnChangeWeapon -= SetWeapon;
		}

		private void Update()
		{
			Vector3 vector = ((!target) ? Vector3.up : (target.position - GetAimTransform().position));
			float num = Mathf.Atan2(0f - vector.x, vector.y) * 57.29578f;
			currentWeapon.transform.eulerAngles = new Vector3(0f, 0f, num);
			tracker.TrackTime = Mathf.Abs(num) / 90f * body.Skeleton.Data.FindAnimation(currentAimAnimation).Duration;
		}

		public void Init(UILevel uiLevel, Action initOnOutOfAmmo)
		{
			ui = uiLevel;
			onOutOfAmmo = initOnOutOfAmmo;
		}

		public void StartLevel(Transform initTarget)
		{
			target = initTarget;
			ammo = Player.GetWeaponMaxAmmo();
			currentWeapon.Damage = Player.GetWeaponDamage();
			ui.Ammo(ammo * currentWeapon.SizeMagazine);
			TapZone.OnTap += TryFire;
		}

		public void FinishLevel()
		{
			TapZone.OnTap -= TryFire;
		}

		private void TryFire()
		{
			if (ammo != 0 && currentWeapon.Fire())
			{
				SetFireAnimation();
				ammo--;
				ui.Ammo(ammo * currentWeapon.SizeMagazine);
				if (ammo == 0)
				{
					onOutOfAmmo();
				}
			}
		}

		private void SetWeapon()
		{
			if ((bool)currentWeapon)
			{
				UnityEngine.Object.Destroy(currentWeapon.gameObject);
			}
			currentWeapon = UnityEngine.Object.Instantiate(Player.GetWeaponPrefab(), GetAimTransform());
			SetSkin();
			SetAimAnimation();
		}

		private Transform GetAimTransform()
		{
			switch (Player.CurrentWeapon)
			{
			case TypeWeapon.Ak:
			case TypeWeapon.Scar:
			case TypeWeapon.Shotgun:
				return boneShoulder;
			case TypeWeapon.Pickaxe:
			case TypeWeapon.Batarang:
			case TypeWeapon.Hummer:
			case TypeWeapon.Katana:
			case TypeWeapon.LightSword:
			case TypeWeapon.Saw:
				return boneHead;
			case TypeWeapon.Pistol:
			case TypeWeapon.Uzi:
				return boneArm;
			default:
				throw new Exception("Unknow weapon type");
			}
		}

		private void SetSkin()
		{
			string empty = string.Empty;
			switch (Player.CurrentWeapon)
			{
			case TypeWeapon.Ak:
				empty = skinAK;
				break;
			case TypeWeapon.Pickaxe:
				empty = skinPickaxe;
				break;
			case TypeWeapon.Batarang:
				empty = skinBatarang;
				break;
			case TypeWeapon.Hummer:
				empty = skinHummer;
				break;
			case TypeWeapon.Katana:
				empty = skinKatana;
				break;
			case TypeWeapon.LightSword:
				empty = skinLightSword;
				break;
			case TypeWeapon.Pistol:
				empty = skinPistol;
				break;
			case TypeWeapon.Scar:
				empty = skinScar;
				break;
			case TypeWeapon.Saw:
				empty = skinSaw;
				break;
			case TypeWeapon.Shotgun:
				empty = skinShotgun;
				break;
			case TypeWeapon.Uzi:
				empty = skinUzi;
				break;
			default:
				throw new Exception("Unknow weapon type");
			}
			body.skeleton.SetSkin(empty);
		}

		private void SetAimAnimation()
		{
			body.AnimationState.ClearTrack(1);
			body.AnimationState.ClearTrack(2);
			switch (Player.CurrentWeapon)
			{
			case TypeWeapon.Ak:
			case TypeWeapon.Scar:
			case TypeWeapon.Shotgun:
				currentAimAnimation = aimShoulder;
				break;
			case TypeWeapon.Pickaxe:
			case TypeWeapon.Batarang:
			case TypeWeapon.Hummer:
			case TypeWeapon.Katana:
			case TypeWeapon.LightSword:
			case TypeWeapon.Saw:
				currentAimAnimation = aimHead;
				break;
			case TypeWeapon.Pistol:
			case TypeWeapon.Uzi:
				currentAimAnimation = aimArm;
				break;
			default:
				throw new Exception("Unknow weapon type");
			}
			tracker = body.AnimationState.SetAnimation(1, currentAimAnimation, false);
		}

		private void SetFireAnimation()
		{
			string empty = string.Empty;
			int num = 0;
			switch (Player.CurrentWeapon)
			{
			case TypeWeapon.Ak:
			case TypeWeapon.Pistol:
			case TypeWeapon.Scar:
			case TypeWeapon.Shotgun:
			case TypeWeapon.Uzi:
				empty = shotFirearms;
				num = 2;
				break;
			case TypeWeapon.Pickaxe:
			case TypeWeapon.Batarang:
			case TypeWeapon.Hummer:
			case TypeWeapon.Katana:
			case TypeWeapon.LightSword:
			case TypeWeapon.Saw:
				empty = shotThrowing;
				num = 1;
				break;
			default:
				throw new Exception("Unknow weapon type");
			}
			TrackEntry trackEntry = body.AnimationState.SetAnimation(num, empty, false);
			trackEntry.Complete += EndFireAnimation;
		}

		private void EndFireAnimation(TrackEntry shotTracker)
		{
			SetAimAnimation();
			shotTracker.Complete -= EndFireAnimation;
		}

		public void Lock(bool value)
		{
			if (value)
			{
				TapZone.OnTap -= TryFire;
			}
			else
			{
				TapZone.OnTap += TryFire;
			}
		}
	}
}
