using UnityEngine;

public class tmDynamicGridParentAssigner : MonoBehaviour
{
	[SerializeField]
	private Transform extentsMarker;

	[SerializeField]
	private Transform gridRoot;

	[SerializeField]
	[Range(1f, 10f)]
	private int xCols;

	[SerializeField]
	[Range(1f, 10f)]
	private int yCols;

	private void OnDrawGizmos()
	{
		if (!Application.isPlaying && !(extentsMarker == null))
		{
			Color color = Gizmos.color;
			Gizmos.color = Color.red;
			Vector3 vector = extentsMarker.localScale / 2f;
			Vector3 vector2 = extentsMarker.position - Vector3.right * vector.x + Vector3.forward * vector.z;
			Vector3 vector3 = extentsMarker.position + Vector3.right * vector.x + Vector3.forward * vector.z;
			Vector3 vector4 = extentsMarker.position - Vector3.right * vector.x - Vector3.forward * vector.z;
			Vector3 vector5 = extentsMarker.position + Vector3.right * vector.x - Vector3.forward * vector.z;
			Gizmos.DrawLine(vector2, vector3);
			Gizmos.DrawLine(vector3, vector5);
			Gizmos.DrawLine(vector5, vector4);
			Gizmos.DrawLine(vector4, vector2);
			Gizmos.color = color;
		}
	}

	public void RebuildCells()
	{
		while (gridRoot.childCount != 0)
		{
			Object.DestroyImmediate(gridRoot.GetChild(0).gameObject);
		}
		for (int i = 0; i < xCols * yCols; i++)
		{
			Transform transform = new GameObject(string.Format("Batch_cell_{0}:{1}", i % xCols, i / yCols)).transform;
			transform.parent = gridRoot;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}
		float num = extentsMarker.position.x - extentsMarker.localScale.x / 2f;
		float num2 = extentsMarker.position.x + extentsMarker.localScale.x / 2f;
		float num3 = extentsMarker.position.z - extentsMarker.localScale.z / 2f;
		float num4 = extentsMarker.position.z + extentsMarker.localScale.z / 2f;
		tmBatchObject[] componentsInChildren = base.transform.GetComponentsInChildren<tmBatchObject>();
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			Vector3 position = componentsInChildren[j].CachedTransform.position;
			int num5 = Mathf.Clamp((int)((position.x - num) / (num2 - num) * (float)xCols), 0, xCols - 1);
			int num6 = Mathf.Clamp((int)((position.z - num3) / (num4 - num3) * (float)yCols), 0, yCols - 1);
			componentsInChildren[j].Root = gridRoot.GetChild(yCols * num6 + num5);
			componentsInChildren[j].BatchingType = tmBatchingType.Dynamic;
		}
	}
}
