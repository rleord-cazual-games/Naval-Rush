using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PinataMasters
{
	[RequireComponent(typeof(Image))]
	public class TweenImageColor : MonoBehaviour
	{
		public delegate void OnFinish();

		[SerializeField]
		private Color begin = Color.white;

		[SerializeField]
		private Color end = Color.black;

		[SerializeField]
		private float duration = 1f;

		[SerializeField]
		private bool ignoreTimeScale;

		private Image image;

		private Coroutine move;

		public Color Begin
		{
			get
			{
				return begin;
			}
			set
			{
				begin = value;
			}
		}

		public Color End
		{
			get
			{
				return end;
			}
			set
			{
				end = value;
			}
		}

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
			image = GetComponent<Image>();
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
			move = StartCoroutine(ChangeColor(onFinish, forward));
		}

		private IEnumerator ChangeColor(OnFinish onFinish, bool forward)
		{
			float time = 0f;
			while (time < duration)
			{
				time += ((!ignoreTimeScale) ? Time.deltaTime : Time.unscaledDeltaTime);
				float t = (forward ? (time / duration) : (1f - time / duration));
				image.color = new Color(Mathf.Lerp(Begin.r, End.r, t), Mathf.Lerp(Begin.g, End.g, t), Mathf.Lerp(Begin.b, End.b, t), Mathf.Lerp(Begin.a, End.a, t));
				yield return null;
			}
			image.color = ((!forward) ? Begin : End);
			move = null;
			onFinish();
		}
	}
}
