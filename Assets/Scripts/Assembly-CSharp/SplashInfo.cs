using System;
using UnityEngine;

[Serializable]
public struct SplashInfo
{
	public string splashName;

	public int width;

	public int height;

	public float AspectRatio
	{
		get
		{
			float num = Mathf.Max(width, height);
			float num2 = Mathf.Min(width, height);
			return num / num2;
		}
	}
}
