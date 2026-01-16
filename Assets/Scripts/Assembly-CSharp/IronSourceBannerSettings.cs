using System;
using UnityEngine;

[Serializable]
public class IronSourceBannerSettings
{
	public enum IronSourceBannerSizeType
	{
		Default = 0,
		Large = 1,
		Rectangle = 2,
		Smart = 3,
		Custom = 4
	}

	public enum IronSourceBannerPosition
	{
		Top = 0,
		Bottom = 1,
		TopLeft = 2,
		TopRight = 3,
		BottomLeft = 4,
		BottomRight = 5
	}

	public IronSourceBannerSizeType sizeType;

	public IronSourceBannerPosition position;

	public Vector2 customBannerSize = new Vector2(100f, 100f);
}
