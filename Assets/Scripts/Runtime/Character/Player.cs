using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseMono
{
    public bool IsPlayer1 => _isPlayer1;

    private int _energy;
    private int _maxEnergy;
    private bool _isPlayer1;
    private InputSystem_Actions _inputActions;
    private InputAction _moveAction;
    
    protected override void InitComponent()
    {
        _inputActions = new InputSystem_Actions();
    }

    public void SetData(bool isPlayer1)
    {
        _isPlayer1 = isPlayer1;
        _moveAction = isPlayer1 ? _inputActions.P1.Move : _inputActions.P2.Move;
        _inputActions.Enable();
    }

    private void Update()
    {
        if (_moveAction == null) return;
        var input = _moveAction.ReadValue<Vector2>();
        if (input != Vector2.zero)
        {
            transform.position += new Vector3(input.x, input.y, 0) * (_gameSetting.moveSpeed * Time.deltaTime);
        }
    }

    protected override void OnDestroy()
    {
        _inputActions?.Disable();
        base.OnDestroy();
    }
}