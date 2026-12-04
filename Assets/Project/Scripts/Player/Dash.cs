using UnityEngine;
using System;
using UnityEngine.InputSystem;
using System.Collections;

public class Dash : MonoBehaviour
{
    [SerializeField] [Range(0f, 50f)] private float _coolDown;
    [SerializeField] private Transform _dashZ;
    [SerializeField] private Transform _dashX;
    [SerializeField] private Transform _dashC;
    [SerializeField] private Transform _dashV;

    private PlayerInput _playerInput;
    private bool _onCoolDown;

    public event Action Dashed; 

    private void Awake()
    {
        _playerInput = new PlayerInput();
        _onCoolDown = false;

        if (_dashZ == null)
        {
            throw new NullReferenceException();
        }

        if (_dashX == null)
        {
            throw new NullReferenceException();
        }

        if (_dashC == null)
        {
            throw new NullReferenceException();
        }

        if (_dashV == null)
        {
            throw new NullReferenceException();
        }
    }

    private void OnEnable()
    {
        _playerInput.Enable();

        _playerInput.Movement.DashZ.performed += DashZ;
        _playerInput.Movement.DashX.performed += DashX;
        _playerInput.Movement.DashC.performed += DashC;
        _playerInput.Movement.DashV.performed += DashV;
    }

    private void OnDisable()
    {
        _playerInput.Disable();

        _playerInput.Movement.DashZ.performed -= DashZ;
        _playerInput.Movement.DashX.performed -= DashX;
        _playerInput.Movement.DashC.performed -= DashC;
        _playerInput.Movement.DashV.performed -= DashV;
    }

    private void DashZ(InputAction.CallbackContext context)
    {
        if (_onCoolDown) return;

        _onCoolDown = true;
        transform.position = _dashZ.position;

        Dashed?.Invoke();
        StartCoroutine(CoolDown());
    }

    private void DashX(InputAction.CallbackContext context)
    {
        if (_onCoolDown) return;

        _onCoolDown = true;
        transform.position = _dashX.position;

        Dashed?.Invoke();
        StartCoroutine(CoolDown());
    }

    private void DashC(InputAction.CallbackContext context)
    {
        if (_onCoolDown) return;

        _onCoolDown = true;
        transform.position = _dashC.position;

        Dashed?.Invoke();
        StartCoroutine(CoolDown());
    }

    private void DashV(InputAction.CallbackContext context)
    {
        if (_onCoolDown) return;

        _onCoolDown = true;
        transform.position = _dashV.position;

        Dashed?.Invoke();
        StartCoroutine(CoolDown());
    }

    private IEnumerator CoolDown()
    {
        yield return new WaitForSeconds(_coolDown);

        _onCoolDown = false;
    }
}
