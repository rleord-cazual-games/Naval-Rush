using UnityEngine;

namespace PinataMasters
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	public class CameraScale : MonoBehaviour
	{
		private enum Anchor
		{
			Center = 0,
			Top = 1,
			Bottom = 2
		}

		[SerializeField]
		private float width = 5f;

		[SerializeField]
		private Anchor anchor;

		private Camera gameCamera;

		private float currentAspect;

		private Camera GameCamera
		{
			get
			{
				if (gameCamera == null)
				{
					gameCamera = GetComponent<Camera>();
				}
				return gameCamera;
			}
		}

		private void Awake()
		{
			ChangeCameraSize();
		}

		private void ChangeCameraSize()
		{
			float orthographicSize = GameCamera.orthographicSize;
			GameCamera.orthographicSize = width / GameCamera.aspect;
			switch (anchor)
			{
			case Anchor.Top:
				GameCamera.transform.position = Vector3.up * (orthographicSize - GameCamera.orthographicSize);
				break;
			case Anchor.Bottom:
				GameCamera.transform.position = Vector3.down * (orthographicSize - GameCamera.orthographicSize);
				break;
			case Anchor.Center:
				GameCamera.transform.position = Vector3.zero;
				break;
			}
		}
	}
}
