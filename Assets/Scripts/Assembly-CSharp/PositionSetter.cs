using UnityEngine;

[AddComponentMenu("Playgendary/Size/PositionSetter")]
public class PositionSetter : SizeSetter
{
	public SizeFactor positionFactorType = SizeFactor.MinFactor;

	protected override void UpdateSize()
	{
		SizeHelper.RecalculatePosition(base.transform, positionFactorType, roundFloatPreference);
	}
}
