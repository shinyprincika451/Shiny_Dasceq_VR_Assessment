using System.Collections;
using UnityEngine;

/// <summary>Reusable CanvasGroup fade. Runs only while a fade is in progress.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupFader : MonoBehaviour
{
    [SerializeField, Min(0f)] private float duration = 0.4f;
    [SerializeField] private bool visibleOnStart;

    private CanvasGroup group;
    private Coroutine routine;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = visibleOnStart ? 1f : 0f;
        SetInteractable(visibleOnStart);
    }

    public void Show()
    {
        FadeTo(1f);
    }

    public void Hide()
    {
        FadeTo(0f);
    }

    private void FadeTo(float target)
    {
        if (routine != null)
            StopCoroutine(routine);

        SetInteractable(target > 0f);
        routine = StartCoroutine(Fade(target));
    }

    private IEnumerator Fade(float target)
    {
        float start = group.alpha;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            group.alpha = Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, time / duration));
            yield return null;
        }

        group.alpha = target;
        routine = null;
    }

    private void SetInteractable(bool value)
    {
        group.interactable = value;
        group.blocksRaycasts = value;
    }
}
