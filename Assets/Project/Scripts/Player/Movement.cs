using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class Movement : MonoBehaviour
{
    [SerializeField] [Range(0f, 100f)] private float _speed;

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rb;
    private PlayerInput _playerInput;
    
    private Vector2 _moveDirection;
    
    public bool IsKnockedBack { get; set; }

    private void Awake()
    {
        _playerInput = new PlayerInput();
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _playerInput.Enable();
    }

    private void OnDisable()
    {
        _playerInput.Disable();
    }

    private void Update()
    {
        _moveDirection = _playerInput.Movement.Move.ReadValue<Vector2>();

        _animator.SetBool("Running", _moveDirection != Vector2.zero);
        Flip();
    }

    private void FixedUpdate()
    {
        if (IsKnockedBack) return;

       _rb.linearVelocity = _moveDirection * _speed;
    }

    private void Flip()
    {
        if (_moveDirection.x < -0.01f)
        {
            _spriteRenderer.flipX = true;
        }
        else if (_moveDirection.x > 0.01f)
        {
            _spriteRenderer.flipX = false;
        }
    }
}
