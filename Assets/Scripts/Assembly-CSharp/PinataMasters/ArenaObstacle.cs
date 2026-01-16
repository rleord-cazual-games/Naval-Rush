using UnityEngine;

namespace PinataMasters
{
	public class ArenaObstacle : MonoBehaviour
	{
		[SerializeField]
		private TweenPosition tweenPosition;

		[SerializeField]
		private Transform begin;

		[SerializeField]
		private Transform end;

		private void Start()
		{
			tweenPosition.beginPosition = new Vector3(begin.localPosition.x, begin.localPosition.y, tweenPosition.transform.position.z);
			tweenPosition.endPosition = new Vector3(end.localPosition.x, end.localPosition.y, tweenPosition.transform.position.z);
			tweenPosition.Play(true);
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.magenta;
			Gizmos.DrawLine(new Vector2(begin.position.x, begin.position.y), new Vector2(end.position.x, end.position.y));
		}
	}
}
