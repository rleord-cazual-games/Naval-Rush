using UnityEngine;

public class TweenGUICellSize : Tweener
{
	public float beginSize;

	public float endSize;

	[SerializeField]
	private GUILayoutCell target;

	[SerializeField]
	private GUILayouter rootLayouter;

	[SerializeField]
	private GUILayouter targetCellLayouter;

	public GUILayoutCell Target
	{
		get
		{
			return target;
		}
		set
		{
			target = value;
			targetCellLayouter = null;
			rootLayouter = null;
			InitializeLayouters();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		InitializeLayouters();
	}

	protected override void TweenUpdateRuntime(float factor, bool isFinished)
	{
		if (target != null)
		{
			target.SizeValue = beginSize + (endSize - beginSize) * factor;
		}
		if (targetCellLayouter != null)
		{
			targetCellLayouter.UpdateLayout();
		}
	}

	private void InitializeLayouters()
	{
		if (!(target != null))
		{
			return;
		}
		Transform parent = target.CachedTransform.parent;
		if (!(parent != null))
		{
			return;
		}
		if (targetCellLayouter == null)
		{
			targetCellLayouter = parent.GetComponent<GUILayouter>();
		}
		if (!(rootLayouter == null))
		{
			return;
		}
		GUILayouter[] componentsInParent = target.GetComponentsInParent<GUILayouter>();
		for (int i = 0; i < componentsInParent.Length; i++)
		{
			if (componentsInParent[i].IsRootLayouter)
			{
				rootLayouter = componentsInParent[i];
				break;
			}
		}
	}
}
