using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Single owner of the puzzle state. Decides placements, counts placed shapes and raises the events
/// that the dashboard, completion panel and door listen to.
/// </summary>
public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle")]
    [SerializeField] private PuzzleShape[] shapes;
    [SerializeField] private ShapeHolder[] holders;

    [Header("Services")]
    [SerializeField] private PuzzleTimer timer;
    [SerializeField] private AudioManager audioManager;

    /// <summary>Placed count, total count.</summary>
    public event Action<int, int> ProgressChanged;
    public event Action<PuzzleShape, ShapeStatus> ShapeStatusChanged;
    public event Action<PuzzleShape> ShapePlaced;
    public event Action<PuzzleShape, ShapeHolder> PlacementRejected;

    /// <summary>Raised exactly once per run, with the final time in whole seconds.</summary>
    public event Action<int> Completed;

    /// <summary>Raised after a reset. True when it was a restart (the timer is already running).</summary>
    public event Action<bool> PuzzleReset;

    private readonly HashSet<PuzzleShape> placedShapes = new HashSet<PuzzleShape>();

    public int PlacedCount => placedShapes.Count;
    public int TotalCount => shapes.Length;
    public bool IsCompleted { get; private set; }
    public PuzzleTimer Timer => timer;

    private void OnEnable()
    {
        foreach (PuzzleShape shape in shapes)
        {
            shape.Grabbed += OnGrabbed;
            shape.DroppedInHolder += OnDroppedInHolder;
            shape.DroppedOutside += OnBackToWaiting;
            shape.ReturnedHome += OnBackToWaiting;
            shape.Snapped += OnSnapped;
        }
    }

    private void OnDisable()
    {
        foreach (PuzzleShape shape in shapes)
        {
            if (shape == null)
                continue;

            shape.Grabbed -= OnGrabbed;
            shape.DroppedInHolder -= OnDroppedInHolder;
            shape.DroppedOutside -= OnBackToWaiting;
            shape.ReturnedHome -= OnBackToWaiting;
            shape.Snapped -= OnSnapped;
        }
    }

    private void Start()
    {
        timer.StartTimer();
    }

    /// <summary>Restores everything. The timer stays at 00:00 until the next grab.</summary>
    public void ResetPuzzle()
    {
        RestoreInitialState(false);
    }

    /// <summary>Restores everything and starts timing a new run immediately.</summary>
    public void RestartPuzzle()
    {
        RestoreInitialState(true);
    }

    private void RestoreInitialState(bool startTimer)
    {
        IsCompleted = false;
        placedShapes.Clear();

        foreach (PuzzleShape shape in shapes)
        {
            shape.ResetShape();
            ShapeStatusChanged?.Invoke(shape, ShapeStatus.Waiting);
        }

        foreach (ShapeHolder holder in holders)
            holder.ResetHolder();

        timer.ResetTimer();
        if (startTimer)
            timer.StartTimer();

        ProgressChanged?.Invoke(PlacedCount, TotalCount);
        PuzzleReset?.Invoke(startTimer);
    }

    private void OnGrabbed(PuzzleShape shape)
    {
        if (!IsCompleted)
            timer.StartTimer();

        ShapeStatusChanged?.Invoke(shape, ShapeStatus.Held);
    }

    private void OnBackToWaiting(PuzzleShape shape)
    {
        ShapeStatusChanged?.Invoke(shape, ShapeStatus.Waiting);
    }

    private void OnDroppedInHolder(PuzzleShape shape, ShapeHolder holder)
    {
        if (placedShapes.Contains(shape))
            return;

        if (holder.CanAccept(shape))
        {
            holder.Occupy(shape);
            shape.SnapTo(holder.SnapPoint);
            return;
        }

        shape.ReturnHome();
        audioManager.PlayIncorrect();
        ShapeStatusChanged?.Invoke(shape, ShapeStatus.Incorrect);
        PlacementRejected?.Invoke(shape, holder);
    }

    private void OnSnapped(PuzzleShape shape)
    {
        // HashSet.Add returns false for a shape that was already counted.
        if (!placedShapes.Add(shape))
            return;

        audioManager.PlayCorrect();
        ShapeStatusChanged?.Invoke(shape, ShapeStatus.Placed);
        ProgressChanged?.Invoke(PlacedCount, TotalCount);
        ShapePlaced?.Invoke(shape);

        if (IsCompleted || PlacedCount < TotalCount)
            return;

        IsCompleted = true;
        timer.StopTimer();
        audioManager.PlayCompleted();
        Completed?.Invoke(timer.ElapsedSeconds);
    }
}
