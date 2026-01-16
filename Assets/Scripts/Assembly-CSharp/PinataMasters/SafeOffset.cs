using UnityEngine;

namespace PinataMasters
{
	public static class SafeOffset
	{
		public static float Top
		{
			get
			{
				Rect safeArea = Screen.safeArea;
				return ((float)Screen.height - safeArea.yMax) / (float)Screen.height;
			}
		}

		public static float Bottom
		{
			get
			{
				return Screen.safeArea.yMin / (float)Screen.height;
			}
		}

		public static float TopWithBanner
		{
			get
			{
				Rect safeArea = Screen.safeArea;
				return ((float)Screen.height - safeArea.yMax + 200f) / (float)Screen.height;
			}
		}
	}
}
