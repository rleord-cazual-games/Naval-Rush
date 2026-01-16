using System;

public struct LLAndroidButtonOnPopup
{
	public enum ButtonIndex
	{
		Positive = 0,
		Negative = 1,
		Neutral = 2
	}

	public string label;

	public Action clickCallback;

	public ButtonIndex index;
}
