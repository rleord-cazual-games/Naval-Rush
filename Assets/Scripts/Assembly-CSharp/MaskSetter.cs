using UnityEngine;

[AddComponentMenu("Playgendary/Size/MaskSetter")]
public class MaskSetter : SizeSetter
{
	public SizeFactor maskFactorType = SizeFactor.MinFactor;

	public SizeFactor positionFactorType = SizeFactor.MinFactor;

	protected override void UpdateSize()
	{
		SizeHelper.RecalculateMask(GetComponent<tk2dUIMask>(), maskFactorType, roundFloatPreference);
		SizeHelper.RecalculatePosition(base.transform, positionFactorType, roundFloatPreference);
	}
}
