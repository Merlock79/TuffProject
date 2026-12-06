using System.Collections.Generic;
using UnityEngine;

/// <summary>Draws the visible front along shared edges of provinces owned by opposing factions.</summary>
public sealed class FrontlineView : MonoBehaviour
{
    public ProvinceControl[] Provinces;
    public float TileSize = 7f;
    public float SurfaceY = -0.13f;
    public Material FrontMaterial;

    private Transform lineRoot;

    public void Configure(ProvinceControl[] provinces, float tileSize, float surfaceY, Material frontMaterial)
    {
        Provinces = provinces;
        TileSize = tileSize;
        SurfaceY = surfaceY;
        FrontMaterial = frontMaterial;
    }

    /// <summary>Rebuild after an authoritative province ownership update.</summary>
    public void Rebuild()
    {
        if (lineRoot != null)
        {
            for (int i = lineRoot.childCount - 1; i >= 0; i--)
            {
                var child = lineRoot.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(child);
                else DestroyImmediate(child);
            }
        }
        else
        {
            var existing = transform.Find("Generated Front Segments");
            if (existing != null) lineRoot = existing;
        }

        if (lineRoot == null)
        {
            var group = new GameObject("Generated Front Segments");
            lineRoot = group.transform;
            lineRoot.SetParent(transform, false);
        }
        if (Provinces == null || FrontMaterial == null) return;

        var byCell = new Dictionary<Vector2Int, ProvinceControl>();
        foreach (var province in Provinces)
            if (province != null) byCell[province.GridPosition] = province;

        foreach (var province in Provinces)
        {
            if (province == null || province.Owner == MapFaction.Neutral) continue;
            var cell = province.GridPosition;
            if (byCell.TryGetValue(cell + Vector2Int.right, out var east))
                AddBoundaryIfContested(province, east, vertical: true);
            if (byCell.TryGetValue(cell + Vector2Int.up, out var north))
                AddBoundaryIfContested(province, north, vertical: false);
        }
    }

    private void AddBoundaryIfContested(ProvinceControl first, ProvinceControl second, bool vertical)
    {
        if (second.Owner == MapFaction.Neutral || first.Owner == second.Owner) return;

        Vector3 position;
        Vector3 scale;
        Vector3 a = first.transform.position;
        Vector3 b = second.transform.position;
        if (vertical)
        {
            position = new Vector3((a.x + b.x) * 0.5f, SurfaceY, (a.z + b.z) * 0.5f);
            scale = new Vector3(0.14f, 0.035f, TileSize);
        }
        else
        {
            position = new Vector3((a.x + b.x) * 0.5f, SurfaceY, (a.z + b.z) * 0.5f);
            scale = new Vector3(TileSize, 0.035f, 0.14f);
        }

        var segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = "Линия соприкосновения";
        segment.transform.SetParent(lineRoot, false);
        segment.transform.position = position;
        segment.transform.localScale = scale;
        segment.GetComponent<Renderer>().sharedMaterial = FrontMaterial;
        var collider = segment.GetComponent<Collider>();
        if (collider != null)
        {
            if (Application.isPlaying) Destroy(collider);
            else DestroyImmediate(collider);
        }
    }
}
