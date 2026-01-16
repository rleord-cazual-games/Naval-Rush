using UnityEngine;

public static class ScreenDimensions
{
	public const int IPHONE_6_HEIGHT = 1334;

	public const int IPHONE_6_PLUS_HEIGHT = 1920;

	public const int IPAD_PRO_HEIGHT = 2732;

	public const int IPHONE_X_HEIGHT = 2436;

	public const int IPHONE_XR_HEIGHT = 1792;

	public const int IPHONE_XS_MAX_HEIGHT = 2688;

	public static readonly Vector2 ANDROID_REFERENCE_SCREEN = new Vector2(2208f, 1242f);

	public const float ANDROID_DOWNSCALE_RATIO = 1.9f;

	public const float ANDROID_DOWNSCALE_MULTIPLIER = 1.1f;

	public static int Width
	{
		get
		{
			int width = Screen.width;
			int height = Screen.height;
			int num = width;
			float num2 = ((!tk2dSystem.IsRetina) ? 0.5f : 1f);
			num = (int)((float)num * AndroidScreenMultiplier * num2);
			if ((num & 1) != 0)
			{
				num++;
			}
			return num;
		}
	}

	public static int Height
	{
		get
		{
			int width = Screen.width;
			int height = Screen.height;
			int num = height;
			float num2 = ((!tk2dSystem.IsRetina) ? 0.5f : 1f);
			num = (int)((float)num * AndroidScreenMultiplier * num2);
			if ((num & 1) != 0)
			{
				num++;
			}
			return num;
		}
	}

	public static float AndroidScreenMultiplier
	{
		get
		{
			float num = Mathf.Max(Screen.width, Screen.height);
			Vector2 aNDROID_REFERENCE_SCREEN = ANDROID_REFERENCE_SCREEN;
			float x = aNDROID_REFERENCE_SCREEN.x;
			Vector2 aNDROID_REFERENCE_SCREEN2 = ANDROID_REFERENCE_SCREEN;
			float num2 = Mathf.Max(x, aNDROID_REFERENCE_SCREEN2.y);
			float num3 = num2 / num;
			if (IsAndroidDeviceTall)
			{
				num3 *= 1.1f;
			}
			return num3;
		}
	}

	public static bool IsAndroidDeviceTall
	{
		get
		{
			bool result = false;
			int width = Screen.width;
			int height = Screen.height;
			float num = Mathf.Min(width, height);
			float num2 = Mathf.Max(width, height);
			if (num2 >= 1.9f * num)
			{
				result = true;
			}
			return result;
		}
	}
}
