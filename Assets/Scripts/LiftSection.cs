using UnityEngine;
using UnityEngine.UI;

public class LiftSection : MonoBehaviour
{
    [SerializeField] private Transform LiftEntryPoint;
    [SerializeField] private Canvas CallLiftUI;
    [SerializeField] private Button CallLiftUpButton;
    [SerializeField] private Button CallLiftDownButton;

    public Vector3 LiftEntryPos => LiftEntryPoint.position;
    private int FloorNumber;

    private void Awake()
    {
        CallLiftUI.worldCamera = Camera.main;
    }

    public void Initialize(int FloorIdx, bool isTopFloor = false)
    {
        FloorNumber = FloorIdx;
        CallLiftDownButton.gameObject.SetActive(FloorIdx != 0);
        CallLiftUpButton.gameObject.SetActive(!isTopFloor);

        CallLiftUpButton.onClick.AddListener(() => ElevatorManager.Instance.RequestElevator(FloorNumber, ElevatorDir.UP));
        CallLiftDownButton.onClick.AddListener(() => ElevatorManager.Instance.RequestElevator(FloorNumber, ElevatorDir.DOWN));
    }
}