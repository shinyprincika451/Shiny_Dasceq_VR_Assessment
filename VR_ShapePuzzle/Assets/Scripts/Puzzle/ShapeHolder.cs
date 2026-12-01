using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Detects shapes inside its trigger, shows the outline feedback and remembers which shape occupies it.
/// </summary>
public class ShapeHolder : MonoBehaviour
{
    [Header("Shape Settings")]
    [SerializeField] private ShapeType expectedShape;
    [SerializeField] private Transform snapPoint;

    [Header("Visual Feedback")]
    [SerializeField] private Renderer outlineRenderer;

    private readonly List<PuzzleShape> shapesInside = new List<PuzzleShape>();

    private Material outlineMaterial;
    private Color originalColor;
    private PuzzleShape occupant;

    public ShapeType ExpectedShape => expectedShape;
    public Transform SnapPoint => snapPoint != null ? snapPoint : transform;

    private void Awake()
    {
        outlineMaterial = outlineRenderer.material;
        originalColor = outlineMaterial.color;
    }

    public bool CanAccept(PuzzleShape shape)
    {
        return occupant == null && shape.Type == expectedShape;
    }

    /// <summary>Reserves the holder for a shape and keeps the outline green.</summary>
    public void Occupy(PuzzleShape shape)
    {
        occupant = shape;
        RefreshOutline();
    }

    public void ResetHolder()
    {
        occupant = null;
        shapesInside.Clear();
        RefreshOutline();
    }

    private void OnTriggerEnter(Collider other)
    {
        PuzzleShape shape = other.GetComponentInParent<PuzzleShape>();

        if (shape == null || shapesInside.Contains(shape))
            return;

        shapesInside.Add(shape);
        RefreshOutline();
        shape.EnterHolder(this);
    }

    private void OnTriggerExit(Collider other)
    {
        PuzzleShape shape = other.GetComponentInParent<PuzzleShape>();

        if (shape == null)
            return;

        shapesInside.Remove(shape);
        RefreshOutline();
        shape.ExitHolder(this);
    }

    private void RefreshOutline()
    {
        if (occupant != null)
            outlineMaterial.color = Color.green;
        else if (shapesInside.Count == 0)
            outlineMaterial.color = originalColor;
        else
            outlineMaterial.color = shapesInside[shapesInside.Count - 1].Type == expectedShape
                ? Color.green
                : Color.red;
    }

    private void OnDestroy()
    {
        if (outlineMaterial != null)
            Destroy(outlineMaterial);
    }
}
