using UnityEngine;

public class GUIMesh : MonoBehaviour, ILayoutCellHandler
{
	[SerializeField]
	private Renderer meshRenderer;

	[SerializeField]
	private bool isUniformScale = true;

	private Vector3 cachedMeshDimensions = Vector3.zero;

	private Renderer cachedRenderer;

	private Transform cachedTransform;

	private Vector3 CachedMeshDimensions
	{
		get
		{
			if (cachedMeshDimensions == Vector3.zero && cachedRenderer != null)
			{
				cachedMeshDimensions = cachedRenderer.bounds.size;
				Vector3 lossyScale = CachedTransform.lossyScale;
				lossyScale.x = ((!(Mathf.Abs(lossyScale.x) > 0f)) ? 1f : (1f / Mathf.Abs(lossyScale.x)));
				lossyScale.y = ((!(Mathf.Abs(lossyScale.y) > 0f)) ? 1f : (1f / Mathf.Abs(lossyScale.y)));
				lossyScale.z = ((!(Mathf.Abs(lossyScale.z) > 0f)) ? 1f : (1f / Mathf.Abs(lossyScale.z)));
				cachedMeshDimensions.Scale(lossyScale);
			}
			return cachedMeshDimensions;
		}
	}

	private Transform CachedTransform
	{
		get
		{
			if (cachedTransform == null)
			{
				cachedTransform = base.transform;
			}
			return cachedTransform;
		}
	}

	private void Awake()
	{
		InitRendererReference();
	}

	private void InitRendererReference()
	{
		cachedRenderer = ((!(meshRenderer != null)) ? GetComponent<Renderer>() : meshRenderer);
	}

	public virtual void RepositionForCell(LayoutCellInfo info)
	{
		if (cachedRenderer != null)
		{
			Vector3 localPosition = CachedTransform.localPosition;
			if (info.anchor == AnchorType.Center)
			{
				localPosition.x = 0f;
				localPosition.y = 0f;
			}
			else if (info.anchor == AnchorType.Left)
			{
				localPosition.x = (0f - info.cellRect.width) * 0.5f;
			}
			else if (info.anchor == AnchorType.Right)
			{
				localPosition.x = info.cellRect.width * 0.5f;
			}
			else if (info.anchor == AnchorType.Bottom)
			{
				localPosition.y = (0f - info.cellRect.height) * 0.5f;
			}
			else if (info.anchor == AnchorType.Top)
			{
				localPosition.y = info.cellRect.height * 0.5f;
			}
			CachedTransform.localPosition = localPosition;
			Vector3 localScale = new Vector3(info.cellRect.width / CachedMeshDimensions.x, info.cellRect.height / CachedMeshDimensions.y, CachedTransform.localScale.z);
			if (isUniformScale)
			{
				localScale.z = (localScale.y = (localScale.x = Mathf.Min(localScale.x, localScale.y)));
			}
			CachedTransform.localScale = localScale;
		}
	}
}
