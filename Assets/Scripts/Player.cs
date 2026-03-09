using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static Player Instance;

    [Header("REFERENCES")]
    [SerializeField] private Animator Anim;
    [SerializeField] private SpriteRenderer Renderer;
    public Rigidbody2D Rb;
    public Collider2D Collider;

    [Header("INPUT")]
    [SerializeField] private InputActionReference MoveInputAction;

    [Header("SETTINGS")]
    [SerializeField] private float MoveSpeed;
    
    private FaceDirection _FaceDirection = FaceDirection.RIGHT;
    public bool CanMove = true;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }

    private void OnEnable()
    {
        MoveInputAction.action.Enable();
    }

    private void OnDisable()
    {
        MoveInputAction.action.Disable();
    }

    private void Update()
    {
        if (CanMove) HandleMovement();
        HandleCameraClamping();
    }

    private void HandleCameraClamping()
    {
        float halfHeight = Camera.main.orthographicSize;
        float halfWidth = halfHeight * Camera.main.aspect;

        Vector3 pos = transform.position;

        float minX = Camera.main.transform.position.x - halfWidth;
        float maxX = Camera.main.transform.position.x + halfWidth;

        float minY = Camera.main.transform.position.y - halfHeight;
        float maxY = Camera.main.transform.position.y + halfHeight;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }

    private void HandleMovement()
    {
        Vector2 Input = MoveInputAction.action.ReadValue<Vector2>();
        float Horizontal = Input.x;

        if(Horizontal > 0)
        {
            _FaceDirection = FaceDirection.RIGHT;
            UpdateFaceDirection();
        }
        else if(Horizontal < 0)
        {
            _FaceDirection = FaceDirection.LEFT;
            UpdateFaceDirection();
        }

        MoveFacingDirection(Horizontal);
    }
    private void MoveFacingDirection(float horizontal)
    {
        Rb.linearVelocity = new Vector2(horizontal * MoveSpeed, Rb.linearVelocityY);
        Anim.SetBool("walking", horizontal != 0);
    }
    private void UpdateFaceDirection()
    {
        Renderer.flipX = _FaceDirection == FaceDirection.LEFT;
    }
    public void SetSortOrder(int Order)
    {
        Renderer.sortingOrder = Order;
    }
}
