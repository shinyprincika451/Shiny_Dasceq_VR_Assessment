using UnityEngine;

/// <summary>Opens the door when the puzzle is completed and closes it when the puzzle is reset.</summary>
public class DoorController : MonoBehaviour
{
    private static readonly int IsOpen = Animator.StringToHash("IsOpen");

    [SerializeField] private PuzzleManager puzzleManager;
    [SerializeField] private Animator animator;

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
        animator.SetBool(IsOpen, true);
    }

    private void OnPuzzleReset(bool restarted)
    {
        animator.SetBool(IsOpen, false);
    }
}
