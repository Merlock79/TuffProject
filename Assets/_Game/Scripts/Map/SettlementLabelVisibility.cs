using UnityEngine;

/// <summary>Shows smaller settlement labels only after the map is sufficiently zoomed in.</summary>
public sealed class SettlementLabelVisibility : MonoBehaviour
{
    public Renderer MainLabel;
    public Renderer SecondaryLabel;
    public bool ShowAtOverview;
    public float ShowWhenOrthographicSizeIsAtMost = 10f;

    private Camera mapCamera;

    public void Configure(Renderer mainLabel, bool showAtOverview, float showWhenZoomedTo, Renderer secondaryLabel = null)
    {
        MainLabel = mainLabel;
        SecondaryLabel = secondaryLabel;
        ShowAtOverview = showAtOverview;
        ShowWhenOrthographicSizeIsAtMost = showWhenZoomedTo;
        mapCamera = Camera.main;
        ApplyVisibility();
    }

    private void Start()
    {
        if (mapCamera == null) mapCamera = Camera.main;
        ApplyVisibility();
    }

    private void LateUpdate()
    {
        if (mapCamera == null) mapCamera = Camera.main;
        ApplyVisibility();
    }

    private void ApplyVisibility()
    {
        if (mapCamera == null) return;
        bool zoomedIn = mapCamera.orthographicSize <= ShowWhenOrthographicSizeIsAtMost;
        bool showMain = ShowAtOverview || zoomedIn;
        if (MainLabel != null && MainLabel.enabled != showMain) MainLabel.enabled = showMain;
        if (SecondaryLabel != null && SecondaryLabel.enabled != zoomedIn) SecondaryLabel.enabled = zoomedIn;
    }
}
