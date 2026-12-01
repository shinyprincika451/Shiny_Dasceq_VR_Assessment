using TMPro;
using UnityEngine;

/// <summary>Presents puzzle progress. Updates only in response to puzzle events.</summary>
public class PuzzleDashboard : MonoBehaviour
{
    private const string StartMessage = "Pick up a shape to begin.";
    private const string RunningMessage = "Timer running - match every shape!";
    private const string ProgressMessage = "Match each shape to its holder.";
    private const string CompletedMessage = "All shapes matched. The door is open.";

    [SerializeField] private PuzzleManager puzzleManager;

    [Header("Views")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text remainingText;
    [SerializeField] private TMP_Text matchedText;
    [SerializeField] private ShapeStatusRow[] rows;
    [SerializeField] private FeedbackBanner feedback;

    private void OnEnable()
    {
        puzzleManager.ProgressChanged += OnProgressChanged;
        puzzleManager.ShapeStatusChanged += OnShapeStatusChanged;
        puzzleManager.ShapePlaced += OnShapePlaced;
        puzzleManager.PlacementRejected += OnPlacementRejected;
        puzzleManager.Completed += OnCompleted;
        puzzleManager.PuzzleReset += OnPuzzleReset;
        puzzleManager.Timer.SecondChanged += OnSecondChanged;
    }

    private void OnDisable()
    {
        puzzleManager.ProgressChanged -= OnProgressChanged;
        puzzleManager.ShapeStatusChanged -= OnShapeStatusChanged;
        puzzleManager.ShapePlaced -= OnShapePlaced;
        puzzleManager.PlacementRejected -= OnPlacementRejected;
        puzzleManager.Completed -= OnCompleted;
        puzzleManager.PuzzleReset -= OnPuzzleReset;
        puzzleManager.Timer.SecondChanged -= OnSecondChanged;
    }

    private void Start()
    {
        foreach (ShapeStatusRow row in rows)
            row.SetStatus(ShapeStatus.Waiting);

        OnProgressChanged(puzzleManager.PlacedCount, puzzleManager.TotalCount);
        OnSecondChanged(0);
        feedback.SetDefault(RunningMessage);
    }

    private void OnSecondChanged(int seconds)
    {
        timerText.SetText("{0:00}:{1:00}", seconds / 60, seconds % 60);
    }

    private void OnProgressChanged(int placed, int total)
    {
        remainingText.SetText("{0}", total - placed);
        matchedText.SetText("{0}/{1}", placed, total);
    }

    private void OnShapeStatusChanged(PuzzleShape shape, ShapeStatus status)
    {
        foreach (ShapeStatusRow row in rows)
        {
            if (row.Shape == shape)
                row.SetStatus(status);
        }

        if (status == ShapeStatus.Held)
            feedback.SetDefault(ProgressMessage);
    }

    private void OnShapePlaced(PuzzleShape shape)
    {
        feedback.ShowSuccess($"Correct! {shape.Type} placed.");
    }

    private void OnPlacementRejected(PuzzleShape shape, ShapeHolder holder)
    {
        feedback.ShowError(holder.ExpectedShape == shape.Type
            ? "Incorrect: that holder is already filled."
            : $"Incorrect: the {shape.Type} does not fit the {holder.ExpectedShape} holder.");
    }

    private void OnCompleted(int finalSeconds)
    {
        feedback.SetDefault(CompletedMessage);
    }

    private void OnPuzzleReset(bool restarted)
    {
        feedback.SetDefault(restarted ? RunningMessage : StartMessage);
    }
}
