using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseMono
{
    public bool IsPlayer1 => _isPlayer1;
    public SkillMgr SkillMgr => _skillMgr;
    public bool IsLeft => _isLeft;
    public bool IsCaught => _isCaught;

    private bool _isPlayer1;
    private InputSystem_Actions _inputActions;
    private InputAction _moveAction;
    private SkillMgr _skillMgr;
    private Mask _mask;
    private bool _isLeft;
    private Vector3 _lastPosition;
    private bool _canMove = true;
    private bool _isCatching = false;
    private bool _isCaught = false;
    private Coroutine _directionSwitchCoroutine;

    private GameObject _catch;
    private SpriteRenderer _maskSp;
    private GameObject _over;

    private Coroutine _catchCoroutine;
    private Coroutine _beCaughtCoroutine;

    private Bounds _movementBounds;

    protected override void InitComponent()
    {
        _inputActions = new InputSystem_Actions();
        _skillMgr = gameObject.AddComponent<SkillMgr>();
        _skillMgr.SetData(this);
        _mask = gameObject.GetComponent<Mask>();

        _catch = gameObject.GetChildGameObject("Catch");
        _maskSp = gameObject.GetChildComponent<SpriteRenderer>("Catch/Mask");
        _over = gameObject.GetChildGameObject("Catch/Over");

        _catch.SetActive(false);
    }

    protected override void OnInit()
    {
        _isLeft = true;
        _lastPosition = transform.position;
        _isCaught = false;
    }

    public void SetData(bool isPlayer1, Bounds bounds)
    {
        _isPlayer1 = isPlayer1;
        _movementBounds = bounds;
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
    }

    public void ResetData()
    {
        _skillMgr.ResetData();
        _mask?.MoveRole(true);
        _canMove = true;
        _isCatching = false;
        _isCaught = false;
        _catch.SetActive(false);
        var index = GameManager.Instance.CurrentNpcMaskIndex;
        _mask?.ApplyMask(index > 0 ? (PlayerMaskType)index : PlayerMaskType.Mask1);

        if (_directionSwitchCoroutine != null)
        {
            StopCoroutine(_directionSwitchCoroutine);
            _directionSwitchCoroutine = null;
        }

        if (_catchCoroutine != null)
        {
            StopCoroutine(_catchCoroutine);
            _catchCoroutine = null;
        }

        if (_beCaughtCoroutine != null)
        {
            StopCoroutine(_beCaughtCoroutine);
            _beCaughtCoroutine = null;
        }
    }

    public void Catch(float? positionX = null)
    {
        if (!IsPlayer1) return;

        if (_catchCoroutine != null)
        {
            StopCoroutine(_catchCoroutine);
        }

        _isCatching = true;
        _mask.MoveRole(false);
        _catch.SetActive(true);
        _over.SetActive(false);
        _maskSp.gameObject.SetActive(true);

        if (positionX != null)
        {
            var playerX = transform.position.x;
            var shouldFlip = positionX > playerX;
            _maskSp.flipX = shouldFlip;
        }

        _catchCoroutine = StartCoroutine(CatchRoutine());
    }

    public void BeCaught()
    {
        if (_isPlayer1) return;
        if (_isCaught) return;
        if (_beCaughtCoroutine != null)
        {
            StopCoroutine(_beCaughtCoroutine);
        }

        _maskSp.gameObject.SetActive(false);
        _over.SetActive(true);
        _catch.SetActive(true);
        _mask.MoveRole(false);
        _beCaughtCoroutine = StartCoroutine(BeCaughtRoutine());
    }

    private IEnumerator BeCaughtRoutine()
    {
        _isCaught = true;
        _canMove = false;

        _gameManager.ChangeState(GameState.GameOver);
        _npcManager.SetEndPause(true);

        yield return new WaitForSeconds(_gameSetting.waitEndTime);
        _npcManager.SetEndPause(false);
        _beCaughtCoroutine = null;
        SetGameEnd();
    }

    private void SetGameEnd()
    {
        if (_gameManager.CurGameState != GameState.GameOver)
        {
            _gameManager.ChangeState(GameState.GameOver);
        }

        var view = _gameManager.UIRoot.OpenView<GameEndView>();
        view.SetData(true);
    }

    private IEnumerator CatchRoutine()
    {
        yield return new WaitForSeconds(_gameSetting.catchWaitTime);

        _over.SetActive(true);
        _maskSp.gameObject.SetActive(false);
        _catch.SetActive(false);

        _isCatching = false;
        _catchCoroutine = null;
        _mask.MoveRole(true);
    }

    private void Update()
    {
        #region Test

        if (_isPlayer1)
        {
            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.R))
            {
                _skillMgr.Energy = 100;
            }
        }

        #endregion

        if (_gameManager.CurGameState != GameState.Gameplay &&
            _gameManager.CurGameState != GameState.BeforeGameStart) return;

        if (_moveAction == null || !_canMove || _isCatching || _isCaught) return;

        var input = _moveAction.ReadValue<Vector2>();
        if (input != Vector2.zero)
        {
            var newPosition = transform.position +
                              new Vector3(input.x, input.y, 0) * (_gameSetting.moveSpeed * Time.deltaTime);
            newPosition = ClampPositionToBounds(newPosition);
            transform.position = newPosition;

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

    private Vector3 ClampPositionToBounds(Vector3 position)
    {
        position.x = Mathf.Clamp(position.x, _movementBounds.min.x, _movementBounds.max.x);
        position.y = Mathf.Clamp(position.y, _movementBounds.min.y, _movementBounds.max.y);
        return position;
    }

    private IEnumerator HandleDirectionSwitch(bool nextIsLeft)
    {
        _canMove = false;

        var delay = _mask?.SetDirection(nextIsLeft) ?? 0f;
        _isLeft = nextIsLeft;

        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }

        _canMove = true;
        _directionSwitchCoroutine = null;
    }

    private void SwitchMask(PlayerMaskType maskType)
    {
        if (_isCaught) return;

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
        if (_isCaught) return;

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
        if (_isCaught) return;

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

        if (_catchCoroutine != null)
        {
            StopCoroutine(_catchCoroutine);
        }

        if (_beCaughtCoroutine != null)
        {
            StopCoroutine(_beCaughtCoroutine);
        }

        base.OnDestroy();
    }
}