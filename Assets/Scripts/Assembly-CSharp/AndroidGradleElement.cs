using System;
using UnityEngine;

[Serializable]
public class AndroidGradleElement
{
	public AndroidGradleTagType type;

	[TextArea(2, 6)]
	public string additionalText;

	public AndroidGradleElement()
	{
	}

	public AndroidGradleElement(AndroidGradleTagType type, string additionalText)
	{
		this.type = type;
		this.additionalText = additionalText;
	}
}
