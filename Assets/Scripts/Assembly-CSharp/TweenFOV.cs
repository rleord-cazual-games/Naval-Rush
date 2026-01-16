using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class TweenFOV : Tweener
{
	public float beginFOV;

	public float endFOV;

	private Camera targetCamera;

	public event Action OnFovUpdate;

	protected override void Awake()
	{
		targetCamera = GetComponent<Camera>();
		base.Awake();
	}

	protected override void TweenUpdateRuntime(float factor, bool isFinished)
	{
		targetCamera.fieldOfView = beginFOV * (1f - factor) + endFOV * factor;
	}

	public override void Update()
	{
		if (this.OnFovUpdate != null)
		{
			this.OnFovUpdate();
		}
		base.Update();
	}
}
