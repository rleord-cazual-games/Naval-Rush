using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class LLSplashManager
{
	public struct SplashData
	{
		public Texture2D texture;

		public bool needRotate;

		public float pixelsPerMeter;

		public Vector2 newResolution;
	}

	public const string formatNameLoader = "loader_{0}x{1}";

	public static SplashData GetSplashData(bool isUseLandscapeOrientation)
	{
		string empty = string.Empty;
		bool flag = isUseLandscapeOrientation;
		string empty2 = string.Empty;
		SplashInfo bestFitSplashScreen = GetBestFitSplashScreen(new Vector2(Screen.height, Screen.width), ScriptableSingleton<LLSplashSettings>.Instance.SplashInfos);
		StringBuilder stringBuilder = new StringBuilder();
		empty2 = stringBuilder.Append(bestFitSplashScreen.width).Append("x").Append(bestFitSplashScreen.height)
			.ToString();
		flag = false;
		empty = string.Format("loader_{0}", empty2);
		string str = PathUtils.GetDataRoot().AppendPathComponent("Textures").AppendPathComponent("Loader")
			.AppendWWWFilePrefix();
		string imagePath = str.AppendPathComponent(empty).AppendPathExtention("png");
		Texture2D texture2D = TextureManager.LoadTexture(imagePath, false);
		float num = 1f;
		num = (float)texture2D.width / (float)Screen.width;
		float num2 = (float)texture2D.height / num;
		if (num2 < (float)Screen.height)
		{
			num = num2 / (float)Screen.height * num;
		}
		return new SplashData
		{
			texture = texture2D,
			needRotate = flag,
			pixelsPerMeter = num,
			newResolution = 
			{
				x = (float)texture2D.width / num,
				y = (float)texture2D.height / num
			}
		};
	}

	public static void UnloadTexture(tk2dSpriteFromTexture sprite)
	{
		if (sprite != null)
		{
			sprite.Clear();
			if (sprite.texture != null)
			{
				TextureManager.UnloadTexture((Texture2D)sprite.texture);
				sprite.texture = null;
			}
		}
	}

	private static SplashInfo GetBoundaryInfo(bool isGetMin, List<SplashInfo> infosArray)
	{
		SplashInfo result = infosArray[0];
		foreach (SplashInfo item in infosArray)
		{
			bool num;
			if (isGetMin)
			{
				if (item.height >= result.height)
				{
					continue;
				}
				num = item.width < result.width;
			}
			else
			{
				if (item.height <= result.height)
				{
					continue;
				}
				num = item.width > result.width;
			}
			if (num)
			{
				result = item;
			}
		}
		return result;
	}

	private static SplashInfo GetBestFitSplashScreen(Vector2 screenSize, List<SplashInfo> infosArray)
	{
		SplashInfo result = infosArray[0];
		float num = float.PositiveInfinity;
		float num2 = Mathf.Max(screenSize.x, screenSize.y);
		float num3 = Mathf.Min(screenSize.x, screenSize.y);
		float screenAspectRatio = num2 / num3;
		infosArray.Sort((SplashInfo x, SplashInfo y) => CompareAspectRatio(screenAspectRatio, x).CompareTo(CompareAspectRatio(screenAspectRatio, y)));
		for (int num4 = 0; num4 < infosArray.Count; num4++)
		{
			if (Mathf.Approximately(infosArray[num4].AspectRatio, screenAspectRatio))
			{
				float num5 = Mathf.Max(infosArray[num4].height, infosArray[num4].width);
				float num6 = Mathf.Min(infosArray[num4].height, infosArray[num4].width);
				float num7 = Mathf.Abs(num2 - num5) + Mathf.Abs(num3 - num6);
				if (num7 < num)
				{
					num = num7;
					result = infosArray[num4];
				}
			}
		}
		if (num == float.PositiveInfinity)
		{
			result = infosArray[0];
		}
		CustomDebug.Log("Loaded splash: " + result.splashName + " : " + screenSize.ToString());
		return result;
	}

	private static float CompareAspectRatio(float screenAspectRation, SplashInfo info)
	{
		return Mathf.Abs(screenAspectRation - info.AspectRatio);
	}
}
