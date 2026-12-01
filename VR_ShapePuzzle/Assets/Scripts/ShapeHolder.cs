using UnityEngine;

public class ShapeHolder : MonoBehaviour
{
    [Header("Shape Settings")]
    [SerializeField] private ShapeType expectedShape;

    [Header("Visual Feedback")]
    [SerializeField] private Renderer outlineRenderer;

    private Material outlineMaterial;
    private Color originalColor;

    private void Awake()
    {
        outlineMaterial = outlineRenderer.material;
        originalColor = outlineMaterial.color;
    }

    private void OnTriggerEnter(Collider other)
    {
        PuzzleShape shape = other.GetComponentInParent<PuzzleShape>();

        if (shape == null)
            return;

        if (shape.Type == expectedShape)
        {
            outlineMaterial.color = Color.green;
            Debug.Log("Correct Shape");
        }
        else
        {
            outlineMaterial.color = Color.red;
            Debug.Log("Wrong Shape");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PuzzleShape>() != null)
        {
            outlineMaterial.color = originalColor;
        }
    }

    private void OnDestroy()
    {
        if (outlineMaterial != null)
            Destroy(outlineMaterial);
    }
}