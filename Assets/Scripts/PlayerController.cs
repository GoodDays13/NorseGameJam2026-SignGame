using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAsset;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float acceleration = 15f;
    [SerializeField] private float decel = 20f;
    [SerializeField] private float airAccelFactor = 0.5f;
    [SerializeField] private float jumpSpeed = 8f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Animator animator;

    private Rigidbody _rb;
    private BoxCollider _collider;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private ClimbZone _climbZone;
    private bool _isClimbing;
    private Vector3 _defaultScale;
    private Vector3 _flippedScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<BoxCollider>();
        var map = inputActionAsset.FindActionMap("Player");
        _moveAction = map.FindAction("Move");
        _jumpAction = map.FindAction("Jump");
        _defaultScale = transform.localScale;
        _flippedScale = new Vector3(-_defaultScale.x, _defaultScale.y, _defaultScale.z);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float input = _moveAction.ReadValue<Vector2>().x;
        float targetSpeed = input * speed;
        float currentXSpeed = _rb.linearVelocity.x;
        //Determine when to accelerate or decelerate
        float newXSpeed;
        float realAccel = acceleration;
        float realDecel = decel;

        if (!IsGrounded())
        {
            realAccel *= airAccelFactor;
            realDecel *= airAccelFactor;
        }

        if (_moveAction.ReadValue<Vector2>().x != 0) //Things are being pressed to move...
        {
            newXSpeed = Mathf.MoveTowards(currentXSpeed, targetSpeed, realAccel * Time.deltaTime);
        }
        else //..or they're not
        {
            newXSpeed = Mathf.MoveTowards(currentXSpeed, targetSpeed, realDecel * Time.deltaTime);
        }

        _rb.linearVelocity = new Vector3(newXSpeed, _rb.linearVelocity.y, 0);
        animator.SetFloat("velocityY", _rb.linearVelocity.y);
        animator.SetFloat("speedX", Mathf.Abs(_rb.linearVelocity.x));
    }

    void Update()
    {
        if (_rb.linearVelocity.x > 0)
        {
            transform.localScale = _defaultScale;
        }
        else if (_rb.linearVelocity.x < 0)
        {
            transform.localScale = _flippedScale;
        }
        if (_jumpAction.WasPressedThisFrame())
            if (IsGrounded())
            {
                Jump();
            }
        if (_jumpAction.IsPressed() && !IsGrounded())
            Climb();
    }

    private void Jump()
    {
        _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, jumpSpeed, 0);
    }

    private void Climb()
    {
        if (_isClimbing)
            return;
        if (!_climbZone)
            return;
        if (_climbZone.left && transform.localScale.x > 0)
            return;
        if (!_climbZone.left && transform.localScale.x < 0)
            return;

        Vector3 distance = transform.position - _climbZone.transform.position;
        if (Mathf.Abs(distance.x) > _climbZone.margin.x || Mathf.Abs(distance.y) > _climbZone.margin.y)
            return;

        transform.position = _climbZone.transform.position;
        _rb.isKinematic = true;
        animator.SetTrigger("Climb");
        _isClimbing = true;
    }

    private bool IsGrounded()
    {
        return Physics.CheckBox(
            transform.position + Vector3.down * 0.02f,
            _collider.bounds.extents - 0.01f * Vector3.one,
            Quaternion.identity,
            groundMask);
    }

    public void SetClimbZone(ClimbZone zone)
    {
        _climbZone = zone;
    }

    public void OnClimbEnd()
    {
        if (_climbZone != null)
            transform.position = _climbZone.destination.position;
        _rb.isKinematic = false;
        _isClimbing = false;
    }
}
