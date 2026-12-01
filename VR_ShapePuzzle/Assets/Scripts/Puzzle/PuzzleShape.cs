using System;
using System.Collections;
using System.Collections.Generic;
using Oculus.Interaction;
using UnityEngine;

public enum ShapeType
{
    Cube,
    Sphere,
    Cylinder
}

public enum ShapeStatus
{
    Waiting,
    Held,
    Placed,
    Incorrect
}

/// <summary>
/// A grabbable puzzle piece. Reports grabs and releases, and performs the snap, return and reset
/// motions requested by <see cref="PuzzleManager"/>. It never decides whether a placement is correct.
/// </summary>
public class PuzzleShape : MonoBehaviour
{
    [SerializeField] private ShapeType shapeType;

    [Header("Motion")]
    [SerializeField, Min(0f)] private float snapDuration = 0.25f;
    [SerializeField, Min(0f)] private float returnDelay = 0.8f;
    [SerializeField, Min(0f)] private float returnDuration = 0.5f;

    /// <summary>Grabbed by the first hand or controller.</summary>
    public event Action<PuzzleShape> Grabbed;

    /// <summary>Fully released by the player while inside (or falling into) a holder.</summary>
    public event Action<PuzzleShape, ShapeHolder> DroppedInHolder;

    /// <summary>Fully released by the player outside every holder.</summary>
    public event Action<PuzzleShape> DroppedOutside;

    /// <summary>Finished moving onto the snap point of a holder.</summary>
    public event Action<PuzzleShape> Snapped;

    /// <summary>Finished moving back to its start pose after a wrong placement.</summary>
    public event Action<PuzzleShape> ReturnedHome;

    private enum State
    {
        Free,
        Held,
        ReturnPending,
        Moving,
        Placed
    }

    private static readonly WaitForFixedUpdate WaitForPhysics = new WaitForFixedUpdate();

    private readonly List<MonoBehaviour> grabInteractables = new List<MonoBehaviour>();
    private readonly List<ShapeHolder> touchingHolders = new List<ShapeHolder>();

    private Grabbable grabbable;
    private Rigidbody body;
    private WaitForSeconds returnWait;
    private Coroutine motion;
    private State state;
    private Vector3 homePosition;
    private Quaternion homeRotation;
    private bool homeIsKinematic;
    private bool awaitingPlacement;

    public ShapeType Type => shapeType;

    private void Awake()
    {
        grabbable = GetComponent<Grabbable>();
        body = GetComponent<Rigidbody>();
        returnWait = new WaitForSeconds(returnDelay);

        foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>())
        {
            // Covers GrabInteractable, HandGrabInteractable and any interactable added later.
            if (behaviour is IInteractable && behaviour.enabled)
                grabInteractables.Add(behaviour);
        }

        transform.GetPositionAndRotation(out homePosition, out homeRotation);
        homeIsKinematic = body.isKinematic;
    }

    private void OnEnable()
    {
        grabbable.WhenPointerEventRaised += HandlePointerEvent;
    }

    private void OnDisable()
    {
        grabbable.WhenPointerEventRaised -= HandlePointerEvent;
    }

    // ----- Called by ShapeHolder ----------------------------------------------------------------

    public void EnterHolder(ShapeHolder holder)
    {
        if (!touchingHolders.Contains(holder))
            touchingHolders.Add(holder);

        // Released just above a holder and dropped into it.
        if (state == State.Free && awaitingPlacement && motion == null)
            motion = StartCoroutine(EvaluateRelease());
    }

    public void ExitHolder(ShapeHolder holder)
    {
        touchingHolders.Remove(holder);
    }

    // ----- Called by PuzzleManager --------------------------------------------------------------

    /// <summary>Locks the shape and moves it onto a snap point.</summary>
    public void SnapTo(Transform target)
    {
        StopMotion();
        BeginControlledMotion();
        motion = StartCoroutine(SnapRoutine(target));
    }

    /// <summary>Returns to the start pose after a short delay. Grabbing during the delay cancels the return.</summary>
    public void ReturnHome()
    {
        StopMotion();
        awaitingPlacement = false;
        state = State.ReturnPending;
        motion = StartCoroutine(ReturnRoutine());
    }

    /// <summary>Cancels everything in progress, including an active grab, and restores the start state.</summary>
    public void ResetShape()
    {
        StopMotion();
        BeginControlledMotion();

        // Disabling the Grabbable cancels active grab points without a throw velocity and releases
        // its kinematic lock, so it has to happen before isKinematic is set.
        grabbable.enabled = false;
        body.isKinematic = true;
        MoveTo(homePosition, homeRotation);

        motion = StartCoroutine(FinishResetRoutine());
    }

    // ----- Grab and release ---------------------------------------------------------------------

    private void HandlePointerEvent(PointerEvent evt)
    {
        switch (evt.Type)
        {
            case PointerEventType.Select:
                OnSelected();
                break;
            case PointerEventType.Unselect:
            case PointerEventType.Cancel:
                OnUnselected();
                break;
        }
    }

    private void OnSelected()
    {
        if (state != State.Free && state != State.ReturnPending)
            return;

        StopMotion();
        awaitingPlacement = false;
        state = State.Held;
        Grabbed?.Invoke(this);
    }

    private void OnUnselected()
    {
        // Still held by the other hand, or already handled.
        if (state != State.Held || grabbable.SelectingPointsCount > 0)
            return;

        state = State.Free;
        awaitingPlacement = true;
        motion = StartCoroutine(EvaluateRelease());
    }

    // Waits one physics step so the SDK has finished its own release work (kinematic unlock and
    // throw velocity) before a placement takes control of the Rigidbody.
    private IEnumerator EvaluateRelease()
    {
        yield return WaitForPhysics;
        motion = null;

        if (touchingHolders.Count > 0)
        {
            awaitingPlacement = false;
            DroppedInHolder?.Invoke(this, touchingHolders[touchingHolders.Count - 1]);
        }
        else
        {
            DroppedOutside?.Invoke(this);
        }
    }

    // ----- Motion -------------------------------------------------------------------------------

    private IEnumerator SnapRoutine(Transform target)
    {
        yield return MoveRoutine(target.position, target.rotation, snapDuration);
        motion = null;
        state = State.Placed;
        Snapped?.Invoke(this);
    }

    private IEnumerator ReturnRoutine()
    {
        yield return returnWait;
        BeginControlledMotion();
        yield return MoveRoutine(homePosition, homeRotation, returnDuration);
        EndControlledMotion();
        ReturnedHome?.Invoke(this);
    }

    private IEnumerator FinishResetRoutine()
    {
        // Lets the interactors drop the shape and the trigger exits arrive before grabbing is restored.
        yield return WaitForPhysics;
        yield return null;
        MoveTo(homePosition, homeRotation);
        touchingHolders.Clear();
        grabbable.enabled = true;
        EndControlledMotion();
    }

    private IEnumerator MoveRoutine(Vector3 toPosition, Quaternion toRotation, float duration)
    {
        transform.GetPositionAndRotation(out Vector3 fromPosition, out Quaternion fromRotation);

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0f, 1f, time / duration);
            transform.SetPositionAndRotation(
                Vector3.Lerp(fromPosition, toPosition, t),
                Quaternion.Slerp(fromRotation, toRotation, t));
            yield return null;
        }

        MoveTo(toPosition, toRotation);
    }

    private void BeginControlledMotion()
    {
        awaitingPlacement = false;
        state = State.Moving;
        SetGrabEnabled(false);

        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
        }
    }

    private void EndControlledMotion()
    {
        motion = null;
        body.isKinematic = homeIsKinematic;
        if (!homeIsKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        state = State.Free;
        SetGrabEnabled(true);
    }

    private void MoveTo(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        body.position = position;
        body.rotation = rotation;
    }

    private void SetGrabEnabled(bool value)
    {
        for (int i = 0; i < grabInteractables.Count; i++)
            grabInteractables[i].enabled = value;
    }

    private void StopMotion()
    {
        if (motion == null)
            return;

        StopCoroutine(motion);
        motion = null;
    }
}
