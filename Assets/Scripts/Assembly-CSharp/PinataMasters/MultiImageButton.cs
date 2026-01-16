using System;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	public class MultiImageButton : MonoBehaviour
	{
		[Serializable]
		private struct MultiImage
		{
			public Image Image;

			public Sprite Normal;

			public Sprite Disabled;
		}

		[SerializeField]
		private MultiImage[] multiImage;

		public void Interactable(bool enable)
		{
			MultiImage[] array = this.multiImage;
			for (int i = 0; i < array.Length; i++)
			{
				MultiImage multiImage = array[i];
				multiImage.Image.sprite = ((!enable) ? multiImage.Disabled : multiImage.Normal);
			}
		}
	}
}
