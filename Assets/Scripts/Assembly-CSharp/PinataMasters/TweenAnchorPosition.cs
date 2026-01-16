using System.Collections;
using UnityEngine;

namespace PinataMasters
{
	[RequireComponent(typeof(RectTransform))]
	public class TweenAnchorPosition : MonoBehaviour
	{
		public delegate void OnFinish();

		[Header("Blue")]
		[SerializeField]
		private Vector2 begin = Vector2.zero;

		[Header("Red")]
		[SerializeField]
		private Vector2 end = Vector2.zero;

		[SerializeField]
		private AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[SerializeField]
		private float duration;

		[SerializeField]
		private bool showGizmos;

		[SerializeField]
		private bool ignoreTimeScale;

		private RectTransform rectTransform;

		private Vector2 anchoredPosition;

		private Coroutine move;

		public float Duration
		{
			get
			{
				return duration;
			}
			set
			{
				duration = value;
			}
		}

		private void Awake()
		{
			rectTransform = GetComponent<RectTransform>();
			anchoredPosition = rectTransform.anchoredPosition;
		}

		public void Play(OnFinish onFinish = null, bool forward = true)
		{
			if (move != null)
			{
				StopCoroutine(move);
			}
			onFinish = onFinish ?? ((OnFinish)delegate
			{
			});
			move = StartCoroutine(Move(onFinish, forward));
		}

		private IEnumerator Move(OnFinish onFinish, bool forward)
		{
			Vector2 savedBegin = anchoredPosition + ((!forward) ? end : begin);
			Vector2 savedEnd = anchoredPosition + ((!forward) ? begin : end);
			float time = 0f;
			while (time < duration)
			{
				rectTransform.anchoredPosition = savedBegin + curve.Evaluate(time / duration) * (savedEnd - savedBegin);
				time += ((!ignoreTimeScale) ? Time.deltaTime : Time.unscaledDeltaTime);
				yield return null;
			}
			rectTransform.anchoredPosition = savedEnd;
			move = null;
			onFinish();
		}

		private void OnDrawGizmosSelected()
		{
			if (showGizmos)
			{
				RectTransform component = GetComponent<RectTransform>();
				Rect rect = component.rect;
				float x = rect.x + begin.x;
				float y = rect.y + begin.y;
				float x2 = rect.xMax + begin.x;
				float y2 = rect.yMax + begin.y;
				Vector3[] array = new Vector3[4]
				{
					new Vector3(x, y, 0f),
					new Vector3(x, y2, 0f),
					new Vector3(x2, y2, 0f),
					new Vector3(x2, y, 0f)
				};
				Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
				for (int i = 0; i < 4; i++)
				{
					array[i] = localToWorldMatrix.MultiplyPoint(array[i]);
				}
				Gizmos.color = Color.blue;
				Gizmos.DrawLine(array[0], array[1]);
				Gizmos.DrawLine(array[1], array[2]);
				Gizmos.DrawLine(array[2], array[3]);
				Gizmos.DrawLine(array[3], array[0]);
				x = rect.x + end.x;
				y = rect.y + end.y;
				x2 = rect.xMax + end.x;
				y2 = rect.yMax + end.y;
				array[0] = new Vector3(x, y, 0f);
				array[1] = new Vector3(x, y2, 0f);
				array[2] = new Vector3(x2, y2, 0f);
				array[3] = new Vector3(x2, y, 0f);
				for (int j = 0; j < 4; j++)
				{
					array[j] = localToWorldMatrix.MultiplyPoint(array[j]);
				}
				Gizmos.color = Color.red;
				Gizmos.DrawLine(array[0], array[1]);
				Gizmos.DrawLine(array[1], array[2]);
				Gizmos.DrawLine(array[2], array[3]);
				Gizmos.DrawLine(array[3], array[0]);
			}
		}
	}
}
