using System.Collections.Generic;
using UnityEngine;

public class InteractableOutline : MonoBehaviour
{
    [SerializeField] private Material outlineMaterial;
    [SerializeField] private Color outlineColor = new Color(1f, 0.8f, 0.2f, 1f);
    [SerializeField, Range(0f, 10f)] private float outlineWidth = 4f;

    public bool IsHighlighted { get; private set; }

    private static readonly int ColorId = Shader.PropertyToID("_OutlineColor");
    private static readonly int WidthId = Shader.PropertyToID("_OutlineWidth");

    private Renderer[] renderers;
    private Material outlineInstance;

    private void Awake()
    {
        var found = new List<Renderer>();
        foreach (var r in GetComponentsInChildren<Renderer>(true))
        {
            if (r is MeshRenderer || r is SkinnedMeshRenderer)
                found.Add(r);
        }
        renderers = found.ToArray();

        if (outlineMaterial == null)
        {
            Debug.LogWarning($"{name}: no outline material assigned on InteractableOutline.", this);
            return;
        }

        outlineInstance = new Material(outlineMaterial) { name = outlineMaterial.name + " (Instance)" };
        ApplyOutlineSettings();
    }

    private void OnValidate()
    {
        if (outlineInstance != null) ApplyOutlineSettings();
    }

    private void ApplyOutlineSettings()
    {
        outlineInstance.SetColor(ColorId, outlineColor);
        outlineInstance.SetFloat(WidthId, outlineWidth);
    }

    public void SetHighlight(bool on)
    {
        if (on == IsHighlighted || outlineInstance == null) return;
        IsHighlighted = on;

        foreach (var r in renderers)
        {
            if (r == null) continue;
            var mats = new List<Material>(r.sharedMaterials);
            if (on)
            {
                if (!mats.Contains(outlineInstance)) mats.Add(outlineInstance);
            }
            else
            {
                mats.Remove(outlineInstance);
            }
            r.sharedMaterials = mats.ToArray();
        }
    }

    private void OnDisable()
    {
        SetHighlight(false);
    }

    private void OnDestroy()
    {
        if (outlineInstance != null) Destroy(outlineInstance);
    }
}
