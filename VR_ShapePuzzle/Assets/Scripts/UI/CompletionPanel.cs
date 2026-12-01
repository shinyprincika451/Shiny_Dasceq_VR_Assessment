using TMPro;
using UnityEngine;

/// <summary>Shows the result when the puzzle is completed and hides it on reset.</summary>
[RequireComponent(typeof(CanvasGroupFader))]
public class CompletionPanel : MonoBehaviour
{
    [SerializeField] private PuzzleManager puzzleManager;
    [SerializeField] private TMP_Text finalTimeText;
    [SerializeField] private TMP_Text matchedText;

    private CanvasGroupFader fader;
    private bool isShown;

    private void Awake()
    {
        fader = GetComponent<CanvasGroupFader>();
    }

    private void OnEnable()
    {
        puzzleManager.Completed += OnCompleted;
        puzzleManager.PuzzleReset += OnPuzzleReset;
    }

    private void OnDisable()
    {
        puzzleManager.Completed -= OnCompleted;
        puzzleManager.PuzzleReset -= OnPuzzleReset;
    }

    private void OnCompleted(int finalSeconds)
    {
        finalTimeText.SetText("{0:00}:{1:00}", finalSeconds / 60, finalSeconds % 60);
        matchedText.SetText("{0}/{1}", puzzleManager.PlacedCount, puzzleManager.TotalCount);
        isShown = true;
        fader.Show();
    }

    private void OnPuzzleReset(bool restarted)
    {
        if (!isShown)
            return;

        isShown = false;
        fader.Hide();
    }
}
