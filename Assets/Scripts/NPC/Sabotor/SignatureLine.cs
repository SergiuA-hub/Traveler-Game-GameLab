using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SignatureLine : Graphic
{
    public float signatureAuthenticity = 100f;

    [Header("Line Settings")]
    public float thickness = 3f;
    public float minPointDistance = 1f;

    [Header("Round Settings")]
    [Range(4, 24)]
    public int roundSegments = 12;

    private List<Vector2> points = new List<Vector2>();

    public void AddPoint(Vector3 worldPosition)
    {
        Vector2 localPosition =
            rectTransform.InverseTransformPoint(worldPosition);

        if (points.Count > 0)
        {
            if (Vector2.Distance(
                points[points.Count - 1],
                localPosition) < minPointDistance)
                return;
        }

        points.Add(localPosition);
        SetVerticesDirty();
    }

    public void ClearLine()
    {
        points.Clear();
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        // Draw line segments
        for (int i = 0; i < points.Count - 1; i++)
        {
            DrawSegment(vh, points[i], points[i + 1]);
        }

        // Draw round joints and caps
        for (int i = 0; i < points.Count; i++)
        {
            DrawCircle(vh, points[i]);
        }
    }

    private void DrawSegment(
        VertexHelper vh,
        Vector2 start,
        Vector2 end)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 normal = new Vector2(
            -direction.y,
            direction.x
        ) * thickness / 2f;

        int index = vh.currentVertCount;

        vh.AddVert(start - normal, color, Vector2.zero);
        vh.AddVert(start + normal, color, Vector2.zero);
        vh.AddVert(end + normal, color, Vector2.zero);
        vh.AddVert(end - normal, color, Vector2.zero);

        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index + 2, index + 3, index);
    }

    private void DrawCircle(VertexHelper vh, Vector2 center)
    {
        float radius = thickness / 2f;
        int index = vh.currentVertCount;

        vh.AddVert(center, color, Vector2.zero);

        for (int i = 0; i <= roundSegments; i++)
        {
            float angle = i * Mathf.PI * 2f / roundSegments;

            Vector2 position = center + new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            ) * radius;

            vh.AddVert(position, color, Vector2.zero);
        }

        for (int i = 0; i < roundSegments; i++)
        {
            vh.AddTriangle(
                index,
                index + i + 2,
                index + i + 1
            );
        }
    }
}