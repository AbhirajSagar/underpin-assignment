using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    [SerializeField] private Canvas EnterElevatorUI;
    [SerializeField] private ClickyButton[] FloorBtns;
    [SerializeField] private RectTransform ElevatorButtonContainer;
    [SerializeField] private PolygonCollider2D Collider;

    private Vector3[] ShaftPositions;
    private ElevatorDir Dir = ElevatorDir.IDLE;
    public ElevatorDir GoingInDirection => Dir;

    private bool IsMoving = false;
    private readonly Queue<ElevatorMovement> MovementQueue = new();

    private Player PlayerObj => Player.Instance;

    public bool PlayerInRange { get; private set; }
    public bool PlayerInElevator { get; private set; }

    private void Awake()
    {
        EnterElevatorUI.worldCamera = Camera.main;
        ElevatorButtonContainer.gameObject.SetActive(false);
    }

    private void PrepareFloorButtons(int FloorCount)
    {
        for (int i = 0; i < FloorCount; i++)
        {
            int floorIndex = i;
            FloorBtns[i].gameObject.SetActive(true);
            FloorBtns[i].onClick.AddListener(() => GoToFloor(floorIndex));
        }
    }

    private void EnterPlayerInElevator()
    {
        PlayerObj.transform.SetParent(transform);
        PlayerObj.Rb.simulated = false;
        PlayerObj.Collider.enabled = false;
        PlayerObj.SetSortOrder(2);
        PlayerInElevator = true;
    }

    private void ExitPlayerFromElevator()
    {
        PlayerObj.transform.SetParent(null);
        PlayerObj.Rb.simulated = true;
        PlayerObj.Collider.enabled = true;
        PlayerObj.SetSortOrder(10);
        PlayerInElevator = false;
    }

    public void AssignElevatorShaft(Vector3[] Positions)
    {
        ShaftPositions = Positions;
        PrepareFloorButtons(ShaftPositions.Length);
    }

    public int GetFloorPosition()
    {
        for (int i = 0; i < ShaftPositions.Length; i++)
        {
            if (Vector3.Distance(ShaftPositions[i], transform.position) < 0.1f)
                return i;
        }

        return -1;
    }

    public Vector3 GetFloorPos(int floorIdx)
    {
        return ShaftPositions[floorIdx];
    }

    public void GoToFloor(int floorNumber)
    {
        Vector3 RequestedPosition = ShaftPositions[floorNumber];
        ElevatorMovement movement = new(RequestedPosition);

        MovementQueue.Enqueue(movement);
        TryProcessQueue();
    }

    private void TryProcessQueue()
    {
        if (IsMoving || !MovementQueue.TryDequeue(out ElevatorMovement nextMovement)) return;

        transform.DOMove(nextMovement.TargetPosition, 2f)
        .OnStart(() =>
        {
            if(PlayerInRange)
            EnterPlayerInElevator();

            Dir = nextMovement.TargetPosition.y > transform.position.y ? ElevatorDir.UP : ElevatorDir.DOWN;
            Collider.enabled = false;
            IsMoving = true;
        })
        .OnComplete(() =>
        {
            if(PlayerInElevator)
            ExitPlayerFromElevator();

            Dir = ElevatorDir.IDLE;
            IsMoving = false;
            Collider.enabled = true;
            TryProcessQueue();
        });
    }

    private void OnTriggerEnter2D(Collider2D Other)
    {
        if (Other.CompareTag("Player"))
        {
            ElevatorButtonContainer.gameObject.SetActive(true);
            PlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D Other)
    {
        if (Other.CompareTag("Player") && !IsMoving)
        {
            ElevatorButtonContainer.gameObject.SetActive(false);
            PlayerInRange = false;
        }
    }
}