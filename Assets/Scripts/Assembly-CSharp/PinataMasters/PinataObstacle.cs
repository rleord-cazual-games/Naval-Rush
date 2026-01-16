using System;
using UnityEngine;

namespace PinataMasters
{
	public class PinataObstacle : MonoBehaviour
	{
		[SerializeField]
		[Range(0f, 360f)]
		private float startPosAngle;

		[SerializeField]
		private float circleRadius;

		[SerializeField]
		private float rotateSpeed;

		private float angle;

		private Vector3 center;

		private void Awake()
		{
			center = base.transform.localPosition;
			SetStartPosition(startPosAngle);
		}

		private void Update()
		{
			angle += rotateSpeed * Time.deltaTime;
			Vector3 vector = new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), 0f) * circleRadius;
			base.transform.localPosition = center + vector;
		}

		private void SetStartPosition(float startAngle)
		{
			angle = startAngle * ((float)Math.PI / 180f);
			Vector3 vector = new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), 0f) * circleRadius;
			base.transform.localPosition = center + vector;
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.magenta;
			Gizmos.DrawWireSphere(base.transform.position - base.transform.localPosition, circleRadius);
		}
	}
}
