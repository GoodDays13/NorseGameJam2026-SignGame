using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAsset;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float jumpSpeed = 5f;
    [SerializeField] private LayerMask groundMask;

    private Rigidbody _rb;
    private InputAction _moveAction;
    private InputAction _jumpAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        var map = inputActionAsset.FindActionMap("Player");
        _moveAction = map.FindAction("Move");
        _jumpAction = map.FindAction("Jump");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float input = _moveAction.ReadValue<Vector2>().x;
        float targetSpeed = input * speed;
        float currentXSpeed = _rb.linearVelocity.x;
        float newXSpeed = Mathf.MoveTowards(currentXSpeed, targetSpeed, acceleration * Time.deltaTime);
        _rb.linearVelocity = new Vector3(newXSpeed, _rb.linearVelocity.y, 0);
    }

    void Update()
    {
        if (_jumpAction.WasPressedThisFrame() && IsGrounded())
            Jump();
    }

    private void Jump()
    {
        _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, jumpSpeed, 0);
    }

    private bool IsGrounded()
    {
        return Physics.CheckBox(
            transform.position + Vector3.down * 0.02f, 
            transform.localScale / 2.0f - 0.01f * Vector3.one,
            Quaternion.identity, 
            groundMask);
    }
}
