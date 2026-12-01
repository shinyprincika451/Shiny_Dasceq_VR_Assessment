using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One dashboard line showing the state of a single shape.</summary>
public class ShapeStatusRow : MonoBehaviour
{
    [SerializeField] private PuzzleShape shape;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Image statusPill;

    [Header("Colours")]
    [SerializeField] private Color waitingColor = new Color(0.43f, 0.46f, 0.49f);
    [SerializeField] private Color heldColor = new Color(0.18f, 0.44f, 0.75f);
    [SerializeField] private Color placedColor = new Color(0.16f, 0.5f, 0.3f);
    [SerializeField] private Color incorrectColor = new Color(0.75f, 0.2f, 0.2f);

    public PuzzleShape Shape => shape;

    public void SetStatus(ShapeStatus status)
    {
        switch (status)
        {
            case ShapeStatus.Held:
                Apply("In hand", heldColor);
                break;
            case ShapeStatus.Placed:
                Apply("Placed", placedColor);
                break;
            case ShapeStatus.Incorrect:
                Apply("Wrong holder", incorrectColor);
                break;
            default:
                Apply("Not placed", waitingColor);
                break;
        }
    }

    private void Apply(string label, Color color)
    {
        statusText.SetText(label);
        statusPill.color = color;
    }
}
