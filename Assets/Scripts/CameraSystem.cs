using UnityEngine;

public class CameraSystem : MonoBehaviour
{
    [Header("REFERENCES")]    
    [SerializeField] private Transform CameraTransform;
    [SerializeField] private Transform TargetTransform;
    [SerializeField] private Vector3 Offset;

    [Header("SETTINGS")]
    [SerializeField] private float MaxX;
    [SerializeField] private float MinX;
    [SerializeField] private float MaxY;
    [SerializeField] private float MinY;

    private void Update()
    {
        CameraTransform.position = TargetTransform.position + Offset;
        CameraTransform.position = new Vector3(Mathf.Clamp(CameraTransform.position.x, MinX, MaxX), Mathf.Clamp(CameraTransform.position.y, MinY, MaxY), -10);
    }
}