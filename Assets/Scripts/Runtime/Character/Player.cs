using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseMono
{
    public bool IsPlayer1 => _isPlayer1;
    public SkillMgr SkillMgr => _skillMgr;

    public bool IsLeft => _isLeft;

    private bool _isPlayer1;
    private InputSystem_Actions _inputActions;
    private InputAction _moveAction;
    private SkillMgr _skillMgr;
    private Mask _mask;
    private bool _isLeft;
    private Vector3 _lastPosition;
    private bool _canMove = true;
    private Coroutine _directionSwitchCoroutine;

    protected override void InitComponent()
    {
        _inputActions = new InputSystem_Actions();
        _skillMgr = gameObject.AddComponent<SkillMgr>();
        _skillMgr.SetData(this);
        _mask = gameObject.GetComponent<Mask>();
    }

    protected override void OnInit()
    {
        _isLeft = true;
        _lastPosition = transform.position;
    }

    public void SetData(bool isPlayer1)
    {
        _isPlayer1 = isPlayer1;

        if (isPlayer1)
        {
            _moveAction = _inputActions.P1.Move;

            _inputActions.P1.MaskSwitch1.performed += OnMaskSwitch1;
            _inputActions.P1.MaskSwitch2.performed += OnMaskSwitch2;
            _inputActions.P1.MaskSwitch3.performed += OnMaskSwitch3;
            _inputActions.P1.SkillPrimary.performed += OnSkillPrimary;
            _inputActions.P1.SkillSecondary.performed += OnSkillSecondary;
        }
        else
        {
            _moveAction = _inputActions.P2.Move;

            _inputActions.P2.MaskSwitch1.performed += OnMaskSwitch1;
            _inputActions.P2.MaskSwitch2.performed += OnMaskSwitch2;
            _inputActions.P2.MaskSwitch3.performed += OnMaskSwitch3;
            _inputActions.P2.SkillPrimary.performed += OnSkillPrimary;
        }

        _inputActions.Enable();
        // _mask?.SetDirection(_isLeft);
    }

    public void ResetData()
    {
        _skillMgr.ResetData();
        _canMove = true;
        if (_directionSwitchCoroutine != null)
        {
            StopCoroutine(_directionSwitchCoroutine);
            _directionSwitchCoroutine = null;
        }
    }

    private void Update()
    {
        #region 测试需要删除

        if (_isPlayer1)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                _skillMgr.Energy = 100;
            }

            if (Input.GetKeyDown(KeyCode.T))
            {
                //TriggerEvent(EventKey.NpcSwitchMask, Extensions.RandomOne());
            }
        }
       

        #endregion

        if (_gameManager.CurGameState != GameState.Gameplay && _gameManager.CurGameState != GameState.BeforeGameStart) return;
        if (_moveAction == null || !_canMove) return;
        
        var input = _moveAction.ReadValue<Vector2>();
        if (input != Vector2.zero)
        {
            transform.position += new Vector3(input.x, input.y, 0) * (_gameSetting.moveSpeed * Time.deltaTime);
            
            if (input.x != 0)
            {
                var nextIsLeft = input.x < 0;
                
                if (nextIsLeft != _isLeft)
                {
                    if (_directionSwitchCoroutine != null)
                    {
                        StopCoroutine(_directionSwitchCoroutine);
                    }
                    _directionSwitchCoroutine = StartCoroutine(HandleDirectionSwitch(nextIsLeft));
                }
            }
            
            _lastPosition = transform.position;
        }
    }
    
    private IEnumerator HandleDirectionSwitch(bool nextIsLeft)
    {
        _canMove = false;
        
        var delay = _mask?.SetDirection(nextIsLeft) ?? 0f;
        _isLeft = nextIsLeft;
        
        if (delay > 0)
        {
            yield return new WaitForSeconds(0);
        }
        
        _canMove = true;
        _directionSwitchCoroutine = null;
    }

    private void SwitchMask(PlayerMaskType maskType)
    {
        var key = _isPlayer1 ? EventKey.PlayerSwitchMask1 : EventKey.PlayerSwitchMask2;
        TriggerEvent(key, maskType);
    }

    private void OnMaskSwitch1(InputAction.CallbackContext context)
    {
        if (_gameManager.CurGameState != GameState.Gameplay) return;
        SwitchMask(PlayerMaskType.Mask1);
    }

    private void OnMaskSwitch2(InputAction.CallbackContext context)
    {
        if (_gameManager.CurGameState != GameState.Gameplay) return;
        SwitchMask(PlayerMaskType.Mask2);
    }

    private void OnMaskSwitch3(InputAction.CallbackContext context)
    {
        if (_gameManager.CurGameState != GameState.Gameplay) return;
        SwitchMask(PlayerMaskType.Mask3);
    }

    private void OnSkillPrimary(InputAction.CallbackContext context)
    {
        if (_gameManager.CurGameState != GameState.Gameplay) return;
        if (_isPlayer1)
        {
            _skillMgr.OnP1PrimarySkill();
        }
        else
        {
            _skillMgr.OnP2PrimarySkill();
        }
    }

    private void OnSkillSecondary(InputAction.CallbackContext context)
    {
        if (_gameManager.CurGameState != GameState.Gameplay) return;
        if (_isPlayer1)
        {
            _skillMgr.OnP1SecondarySkill();
        }
    }

    protected override void OnDestroy()
    {
        if (_inputActions != null)
        {
            if (_isPlayer1)
            {
                _inputActions.P1.MaskSwitch1.performed -= OnMaskSwitch1;
                _inputActions.P1.MaskSwitch2.performed -= OnMaskSwitch2;
                _inputActions.P1.MaskSwitch3.performed -= OnMaskSwitch3;
                _inputActions.P1.SkillPrimary.performed -= OnSkillPrimary;
                _inputActions.P1.SkillSecondary.performed -= OnSkillSecondary;
            }
            else
            {
                _inputActions.P2.MaskSwitch1.performed -= OnMaskSwitch1;
                _inputActions.P2.MaskSwitch2.performed -= OnMaskSwitch2;
                _inputActions.P2.MaskSwitch3.performed -= OnMaskSwitch3;
                _inputActions.P2.SkillPrimary.performed -= OnSkillPrimary;
            }

            _inputActions.Disable();
        }

        base.OnDestroy();
    }
}
