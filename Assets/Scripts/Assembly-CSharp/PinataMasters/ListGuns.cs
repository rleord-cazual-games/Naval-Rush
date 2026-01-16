using UnityEngine;

namespace PinataMasters
{
	public class ListGuns : MonoBehaviour
	{
		[SerializeField]
		private ViewGun prefabViewGun;

		[SerializeField]
		private RectTransform separator;

		private void Awake()
		{
			WeaponConfig[] all = Arsenal.GetAll();
			for (int i = 0; i < all.Length; i++)
			{
				ViewGun viewGun = Object.Instantiate(prefabViewGun, base.transform);
				viewGun.Init(all[i].Type);
				if (i < all.Length - 1)
				{
					Object.Instantiate(separator, base.transform);
				}
			}
		}
	}
}
