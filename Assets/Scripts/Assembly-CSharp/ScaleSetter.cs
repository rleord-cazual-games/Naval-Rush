using UnityEngine;

[AddComponentMenu("Playgendary/Size/ScaleSetter")]
public class ScaleSetter : SizeSetter
{
	public SizeFactor scaleFactorType = SizeFactor.MinFactor;

	protected override void UpdateSize()
	{
		SizeHelper.RecalculateScale(base.transform, scaleFactorType, roundFloatPreference);
	}
}
