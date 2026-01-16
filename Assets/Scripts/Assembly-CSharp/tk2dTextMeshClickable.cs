using System;
using System.Collections.Generic;
using UnityEngine;

public class tk2dTextMeshClickable : tk2dTextMesh
{
	[Serializable]
	public class ClickableLink
	{
		public string clickableText;

		public BoxCollider boxCollider;

		[HideInInspector]
		public Bounds bounds;
	}

	[SerializeField]
	private Color clickableColor;

	[SerializeField]
	private ClickableLink[] clickables;

	[SerializeField]
	private float lineThickness = 5f;

	[SerializeField]
	private float lineUpOffset = 8f;

	[SerializeField]
	private Vector2 colliderExtends;

	private string originalText;

	[SerializeField]
	private GameObject underliningGO;

	[SerializeField]
	private MeshFilter underliningMeshFilter;

	[SerializeField]
	private MeshRenderer underliningMeshRenderer;

	public MeshFilter UnderliningMeshFilter
	{
		get
		{
			if (underliningMeshFilter == null)
			{
				CreateUnderliningGO();
			}
			return underliningMeshFilter;
		}
	}

	public MeshRenderer UnderliningMeshRenderer
	{
		get
		{
			if (underliningMeshRenderer == null)
			{
				CreateUnderliningGO();
			}
			return underliningMeshRenderer;
		}
	}

	public GameObject UnderliningGO
	{
		get
		{
			if (underliningGO == null)
			{
				CreateUnderliningGO();
			}
			return underliningGO;
		}
	}

	public override void RepositionForCell(LayoutCellInfo info)
	{
		if (Application.isPlaying)
		{
			SetColors();
		}
		base.RepositionForCell(info);
		Rebuild();
	}

	public void Rebuild()
	{
		string formattedText = GetFormattedText();
		ClickableLink[] array = clickables;
		foreach (ClickableLink clickableLink in array)
		{
			if (IsValidSettings(clickableLink))
			{
				Bounds bounds = (clickableLink.bounds = GetBounds(clickableLink, formattedText));
				clickableLink.bounds.extents /= 2f;
				PlaceBoxCollider(clickableLink, bounds);
			}
		}
		PlaceUnderlining();
	}

	private void SetColors()
	{
		if (string.IsNullOrEmpty(originalText))
		{
			originalText = base.text;
		}
		else
		{
			base.text = originalText;
		}
		ClickableLink[] array = clickables;
		foreach (ClickableLink clickableLink in array)
		{
			base.text = base.text.Replace(clickableLink.clickableText, GetColorTag(clickableColor) + clickableLink.clickableText + GetColorTag(base.color));
		}
	}

	private Bounds GetBounds(ClickableLink clickable, string formattedText)
	{
		Bounds result = default(Bounds);
		int num = formattedText.IndexOf(clickable.clickableText);
		int num2 = num + (clickable.clickableText.Length - 1);
		if (num2 != -1 && num != -1)
		{
			int num3 = 4;
			Vector3[] array = base.CachedMeshFilter.sharedMesh.vertices;
			Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
			Vector3 vector = localToWorldMatrix.MultiplyPoint(array[num * num3]);
			Vector3 vector2 = localToWorldMatrix.MultiplyPoint(array[num * num3 + 2]);
			Vector3 vector3 = localToWorldMatrix.MultiplyPoint(array[num2 * num3 + 1]);
			Vector3 extents = default(Vector3);
			Vector3 center = default(Vector3);
			extents.x = vector3.x - vector.x;
			extents.y = base.FontInst.lineHeight / 4f;
			center.x = (vector.x + vector3.x) / 2f;
			center.y = (vector.y + vector2.y) / 2f;
			result.extents = extents;
			result.center = center;
		}
		return result;
	}

	private bool IsValidSettings(ClickableLink clickable)
	{
		if (clickable.boxCollider == null || string.IsNullOrEmpty(clickable.clickableText))
		{
			return false;
		}
		return true;
	}

	private string GetFormattedText()
	{
		string text = base.FormattedText.ToString();
		return text.Replace(Environment.NewLine, string.Empty);
	}

	private void PlaceBoxCollider(ClickableLink clickable, Bounds bounds)
	{
		Vector3 size = new Vector3(bounds.extents.x + colliderExtends.x, bounds.extents.y + colliderExtends.y, 100f);
		Vector3 point = new Vector3(bounds.center.x, bounds.center.y, base.transform.position.y);
		if (clickable.boxCollider != null)
		{
			clickable.boxCollider.center = base.transform.worldToLocalMatrix.MultiplyPoint(point);
			clickable.boxCollider.size = size;
		}
	}

	private void PlaceUnderlining()
	{
		if (UnderliningMeshFilter.sharedMesh == null)
		{
			UnderliningMeshFilter.sharedMesh = new Mesh();
		}
		Mesh sharedMesh = UnderliningMeshFilter.sharedMesh;
		sharedMesh.Clear();
		List<CombineInstance> list = new List<CombineInstance>();
		for (int i = 0; i < clickables.Length; i++)
		{
			CombineInstance item = default(CombineInstance);
			Mesh mesh = new Mesh();
			Bounds bounds = clickables[i].bounds;
			Vector3[] array = new Vector3[4];
			Vector3 vector = UnderliningGO.transform.worldToLocalMatrix.MultiplyPoint(bounds.center) - Vector3.up * (bounds.extents.y - lineUpOffset);
			array[0] = vector + new Vector3(0f - bounds.extents.x, lineThickness, 0f);
			array[1] = vector + new Vector3(bounds.extents.x, lineThickness, 0f);
			array[2] = vector + new Vector3(bounds.extents.x, 0f - lineThickness, 0f);
			array[3] = vector + new Vector3(0f - bounds.extents.x, 0f - lineThickness, 0f);
			mesh.vertices = array;
			Color[] array2 = new Color[mesh.vertices.Length];
			for (int j = 0; j < mesh.vertices.Length; j++)
			{
				array2[j] = clickableColor;
			}
			mesh.colors = array2;
			int[] array3 = new int[6] { 0, 1, 2, 2, 3, 0 };
			mesh.SetTriangles(array3, 0);
			item.mesh = mesh;
			item.transform = Matrix4x4.identity;
			list.Add(item);
		}
		sharedMesh.CombineMeshes(list.ToArray());
	}

	private void CreateUnderliningGO()
	{
		underliningGO = new GameObject("Underlining");
		underliningGO.transform.parent = base.transform;
		underliningMeshFilter = underliningGO.AddComponent<MeshFilter>();
		underliningMeshRenderer = underliningGO.AddComponent<MeshRenderer>();
		underliningMeshRenderer.sharedMaterial = new Material(GetComponent<MeshRenderer>().sharedMaterial.shader);
	}

	private string GetColorTag(Color c)
	{
		return "^C" + ColorUtility.ToHtmlStringRGBA(c);
	}
}
