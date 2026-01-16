using System;
using UnityEngine;

namespace PinataMasters
{
	public class SceneArena : MonoBehaviour
	{
		private Arena arena;

		private UILevel uiLevel;

		private UILevelResult uiLevelResult;

		private Action<bool> onFinishArena;

		private void Awake()
		{
			arena = GetComponentInChildren<Arena>();
			uiLevel = GetComponentInChildren<UILevel>(true);
			uiLevelResult = GetComponentInChildren<UILevelResult>(true);
			arena.Init(uiLevel);
		}

		public void Play(Action<bool> onFinish)
		{
			onFinishArena = onFinish;
			uiLevel.Show();
			arena.Play(OnFinishArena);
		}

		private void OnFinishArena(Arena.Result result)
		{
			uiLevel.Hide();
			uiLevelResult.Show(Player.GetResultCoins(result.Coins), delegate(UILevelResult.Result X2)
			{
				Hide(result, X2.X2);
			});
		}

		private void Hide(Arena.Result result, bool X2)
		{
			Player.AddCoins((!X2) ? Player.GetResultCoins(result.Coins) : (Player.GetResultCoins(result.Coins) * 2));
			if (result.Win)
			{
				Player.UpLevel();
			}
			onFinishArena(result.Win);
		}

		public void Lock(bool value)
		{
			arena.Lock(value);
		}
	}
}
