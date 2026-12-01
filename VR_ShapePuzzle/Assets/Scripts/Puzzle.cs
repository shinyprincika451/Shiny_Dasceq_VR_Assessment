using UnityEngine;

public enum ShapeType
{
    Cube,
    Sphere,
    Cylinder
}

public class PuzzleShape : MonoBehaviour
{
    [SerializeField] private ShapeType shapeType;

    public ShapeType Type => shapeType;
}