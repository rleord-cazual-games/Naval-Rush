using System;
using System.Collections;
using UnityEngine;

namespace PinataMasters
{
	public class Sheduler : MonoBehaviour
	{
		public static bool IsGameStarted;

		private static Sheduler instance;

		public static event Action OnGameStart;

		public static event Action<bool> OnGameFocus;

		public static event Action OnGameQuit;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Init()
		{
			GameObject gameObject = new GameObject("MonobehaviorSheduler");
			instance = gameObject.AddComponent<Sheduler>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}

		public static Coroutine PlayCoroutine(IEnumerator routine)
		{
			return instance.StartCoroutine(routine);
		}

		private void Awake()
		{
			IsGameStarted = true;
			Sheduler.OnGameStart();
		}

		private void OnApplicationFocus(bool focus)
		{
			Sheduler.OnGameFocus(focus);
		}

		private void OnApplicationQuit()
		{
			Sheduler.OnGameQuit();
		}

		static Sheduler()
		{
			Sheduler.OnGameStart = delegate
			{
			};
			Sheduler.OnGameFocus = delegate
			{
			};
			Sheduler.OnGameQuit = delegate
			{
			};
		}
	}
}
