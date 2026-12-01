using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Message strip. Temporary messages fall back to the current default message.</summary>
public class FeedbackBanner : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Image background;
    [SerializeField, Min(0f)] private float messageDuration = 3f;

    [Header("Colours")]
    [SerializeField] private Color infoColor = new Color(0.27f, 0.42f, 0.57f);
    [SerializeField] private Color successColor = new Color(0.16f, 0.5f, 0.3f);
    [SerializeField] private Color errorColor = new Color(0.75f, 0.2f, 0.2f);

    private WaitForSeconds wait;
    private Coroutine routine;
    private string defaultMessage = string.Empty;

    private void Awake()
    {
        wait = new WaitForSeconds(messageDuration);
    }

    /// <summary>Shows a message that stays until replaced.</summary>
    public void SetDefault(string message)
    {
        defaultMessage = message;
        StopTemporary();
        Apply(message, infoColor);
    }

    public void ShowSuccess(string message)
    {
        ShowTemporary(message, successColor);
    }

    public void ShowError(string message)
    {
        ShowTemporary(message, errorColor);
    }

    private void ShowTemporary(string message, Color color)
    {
        StopTemporary();
        Apply(message, color);
        routine = StartCoroutine(RestoreDefault());
    }

    private IEnumerator RestoreDefault()
    {
        yield return wait;
        routine = null;
        Apply(defaultMessage, infoColor);
    }

    private void StopTemporary()
    {
        if (routine == null)
            return;

        StopCoroutine(routine);
        routine = null;
    }

    private void Apply(string message, Color color)
    {
        messageText.SetText(message);
        background.color = color;
    }
}
