using UnityEngine;

public class ElevatorMovement
{
    public Vector3 TargetPosition {get; private set;}

    public ElevatorMovement(Vector3 targetPosition)
    {
        TargetPosition = targetPosition;
    }
}