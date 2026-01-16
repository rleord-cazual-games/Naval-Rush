using UnityEngine;

namespace PinataMasters
{
	[RequireComponent(typeof(LineRenderer))]
	public class Rope : MonoBehaviour
	{
		private LineRenderer lineRenderer;

		private void Awake()
		{
			lineRenderer = GetComponent<LineRenderer>();
		}

		private void Update()
		{
			lineRenderer.SetPosition(1, base.transform.position);
		}

		public void Init(Vector3 anchor, Vector3 pinataPosition)
		{
			lineRenderer.positionCount = 2;
			lineRenderer.SetPosition(0, anchor);
			lineRenderer.SetPosition(1, pinataPosition);
		}
	}
}
