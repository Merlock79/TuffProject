using UnityEngine;

/// <summary>Faction state for one map province. The faction is the data; material color is only its view.</summary>
public enum MapFaction
{
    Neutral = 0,
    German = 1,
    Soviet = 2
}

public sealed class ProvinceControl : MonoBehaviour
{
    public int ProvinceId;
    public Vector2Int GridPosition;
    public MapFaction Owner;
    public Renderer Surface;
    public Material NeutralMaterial;
    public Material GermanMaterial;
    public Material SovietMaterial;
    public FrontlineView Frontline;

    public void Configure(int id, Vector2Int gridPosition, MapFaction owner, Renderer surface,
        Material neutral, Material german, Material soviet, FrontlineView frontline)
    {
        ProvinceId = id;
        GridPosition = gridPosition;
        Owner = owner;
        Surface = surface;
        NeutralMaterial = neutral;
        GermanMaterial = german;
        SovietMaterial = soviet;
        Frontline = frontline;
        ApplyOwnerColor();
    }

    /// <summary>Call this after capture is confirmed by the game authority.</summary>
    public void SetOwner(MapFaction newOwner)
    {
        if (Owner == newOwner) return;
        Owner = newOwner;
        ApplyOwnerColor();
        if (Frontline != null) Frontline.Rebuild();
    }

    private void ApplyOwnerColor()
    {
        if (Surface == null) return;
        switch (Owner)
        {
            case MapFaction.German: Surface.sharedMaterial = GermanMaterial; break;
            case MapFaction.Soviet: Surface.sharedMaterial = SovietMaterial; break;
            default: Surface.sharedMaterial = NeutralMaterial; break;
        }
    }
}
