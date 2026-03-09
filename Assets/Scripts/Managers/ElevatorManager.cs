using System;
using System.Linq;
using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    public static ElevatorManager Instance {get; private set;}

    [Header("REFERENCES")]
    public Vector2 DistanceBtwSections = Vector2.one;
    public LiftSection LiftSectionPrefab;
    public Elevator ElevatorPrefab;

    [Header("SETTINGS")]
    [Range(1,20)] 
    [SerializeField]
    private int LiftsCount = 3;
    [Range(1, 50)]
    [SerializeField]
    private int FloorsCount = 15;

    private Vector3[,] LiftPositions;
    private Elevator[] Elevators;

    private void Awake()
    {
        Instance = this;
        LiftPositions = new Vector3[LiftsCount,FloorsCount];
        Elevators = new Elevator[LiftsCount];
    }

    private void Start()
    {
        GenerateLifts();
        GenerateElevators();
    }

    private void GenerateElevators()
    {
        for(int i = 0; i < LiftsCount; i++)
        {
            Elevator ElevatorClone = Instantiate(ElevatorPrefab, LiftPositions[i, UnityEngine.Random.Range(0, FloorsCount)], Quaternion.identity, transform);
            Elevators[i] = ElevatorClone;
            Vector3[] ShaftPositionsBottomToTop = Enumerable.Range(0, FloorsCount).Select(FloorIdx => LiftPositions[i, FloorIdx]).ToArray();
            ElevatorClone.AssignElevatorShaft(ShaftPositionsBottomToTop);
        }
    }

    private void GenerateLifts()
    {
        for(int i = 0; i < FloorsCount; i++)
        {
            for(int j = 0; j < LiftsCount; j++)
            {
                LiftSection ls = Instantiate(LiftSectionPrefab, transform);
                ls.transform.localPosition = new Vector3(j * DistanceBtwSections.x, i * DistanceBtwSections.y, 0f);
                LiftPositions[j,i] = ls.LiftEntryPos;
                ls.Initialize(FloorIdx: i, isTopFloor:  i == FloorsCount - 1);
            }
        }
    }

    public void RequestElevator(int floorNumber, ElevatorDir requestedDir)
    {
        //Same Dir Valid -> Idle -> Same Dir....

        Elevator[] SameDirElevators = Array.FindAll(Elevators, E => SameDirValidElevatorMatch(E, requestedDir, floorNumber));
        SameDirElevators = SameDirElevators.OrderBy(E => Math.Abs(E.GetFloorPosition() - floorNumber)).ToArray();
        
        if(SameDirElevators.Length > 0)
        {
            SameDirElevators[0].GoToFloor(floorNumber);
            Vector3 Pos = SameDirElevators[0].GetFloorPos(floorNumber);
            MarkerManager.SetMarker(Pos);
            return;                             
        }
        
        Elevator[] IdleElevators = Array.FindAll(Elevators, E => E.GoingInDirection == ElevatorDir.IDLE);
        IdleElevators = IdleElevators.OrderBy(E => Math.Abs(E.GetFloorPosition() - floorNumber)).ToArray();

        if(IdleElevators.Length > 0)
        {
            IdleElevators[0].GoToFloor(floorNumber);
            Vector3 Pos = IdleElevators[0].GetFloorPos(floorNumber);
            MarkerManager.SetMarker(Pos);
            return;
        }

        Elevator[] SameDirPassed = Array.FindAll(Elevators, E => E.GoingInDirection == requestedDir);
        SameDirPassed = SameDirPassed.OrderBy(E => Math.Abs(E.GetFloorPosition() - floorNumber)).ToArray();

        if(SameDirPassed.Length > 0)
        {
            SameDirPassed[0].GoToFloor(floorNumber);
            Vector3 Pos = SameDirPassed[0].GetFloorPos(floorNumber);
            MarkerManager.SetMarker(Pos);
            return;
        }
    }

    private bool SameDirValidElevatorMatch(Elevator elevator, ElevatorDir dir, int requestedFloorNumber) 
    {
        bool SameDir = elevator.GoingInDirection == dir;
        bool IsValid = false;

        if(dir == ElevatorDir.UP)
            IsValid = elevator.GetFloorPosition() <= requestedFloorNumber;
        else if(dir == ElevatorDir.DOWN)
            IsValid = elevator.GetFloorPosition() >= requestedFloorNumber;
        
        return SameDir && IsValid;
    }
}