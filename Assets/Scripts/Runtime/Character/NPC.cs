using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class NPC : BaseMono
{
    private Bounds _bounds;
    private Vector3 _targetPos;
    private float _waitTime;
    private bool _isMoving;
    private bool _isScapegoat;
    private Mask _mask;
    private bool _isLeft;

    private bool _isStopped;
    private bool _isCaught;
    private Coroutine _randomMoveCoroutine;

    public bool IsLeft => _isLeft;
    public bool IsScapegoat => _isScapegoat;
    public Mask Mask => _mask;

    protected override void InitComponent()
    {
        _mask = gameObject.GetComponent<Mask>();
    }

    protected override void OnInit()
    {
        _isLeft = true;
    }

    protected override void InitEvent()
    {
        AddEvent(EventKey.NpcStopMove, OnNpcStopMove);
    }

    private void OnNpcStopMove(object obj)
    {
        if (obj is bool shouldStop)
        {
            _isStopped = shouldStop;

            if (shouldStop)
            {
                _isMoving = false;
            }
        }
    }

    public void SetData(Bounds bounds)
    {
        _bounds = bounds;
        _isScapegoat = false;
        _isStopped = false;
        _isCaught = false;
        _mask.Reset();

        if (_randomMoveCoroutine != null)
        {
            StopCoroutine(_randomMoveCoroutine);
        }

        _randomMoveCoroutine = StartCoroutine(RandomMove());
    }

    public void SetScapegoat(bool isScapegoat)
    {
        _isScapegoat = isScapegoat;
    }

    public void StopMoveByCatch()
    {
        _isCaught = true;
        _isMoving = false;
    }

    public void ResumeMove()
    {
        _isCaught = false;
    }

    IEnumerator RandomMove()
    {
        while (true)
        {
            _waitTime = Random.Range(_gameSetting.npcMinWaitTime, _gameSetting.npcMaxWaitTime);
            float elapsedWaitTime = 0f;

            while (elapsedWaitTime < _waitTime)
            {
                if (!_isStopped && !_isCaught)
                {
                    elapsedWaitTime += Time.deltaTime;
                }

                yield return null;
            }

            var moveDistance = Random.Range(_gameSetting.npcMinSingleMovementDistance,
                _gameSetting.npcMaxSingleMovementDistance);

            var isHorizontal = Random.value > 0.5f;
            Vector3 direction;

            if (isHorizontal)
            {
                var horizontalDir = Random.value > 0.5f ? 1f : -1f;
                direction = new Vector3(horizontalDir, 0, 0);
            }
            else
            {
                var verticalDir = Random.value > 0.5f ? 1f : -1f;
                direction = new Vector3(0, verticalDir, 0);
            }

            var newPos = transform.position + direction * moveDistance;
            newPos.x = Mathf.Clamp(newPos.x, _bounds.min.x, _bounds.max.x);
            newPos.y = Mathf.Clamp(newPos.y, _bounds.min.y, _bounds.max.y);
            newPos.z = transform.position.z;
            _targetPos = newPos;

            var nextIsLeft = _targetPos.x < transform.position.x;
            var delay = 0f;

            if (isHorizontal && nextIsLeft != _isLeft)
            {
                delay = _mask.SetDirection(nextIsLeft);
                _isLeft = nextIsLeft;
            }

            if (delay > 0)
            {
                var elapsedDelay = 0f;
                while (elapsedDelay < delay)
                {
                    if (!_isStopped && !_isCaught)
                    {
                        elapsedDelay += Time.deltaTime;
                    }

                    yield return null;
                }
            }

            if (!_isStopped && !_isCaught)
            {
                _isMoving = true;
            }
        }
    }

    void Update()
    {
        if (!_isMoving || _isStopped || _isCaught) return;

        transform.position =
            Vector3.MoveTowards(transform.position, _targetPos, _gameSetting.moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, _targetPos) < 0.1f)
        {
            _isMoving = false;
        }
    }

    public void ResetMovement()
    {
        _isMoving = false;
        _isStopped = false;
        _isCaught = false;
        _mask.Reset();

        if (_randomMoveCoroutine != null)
        {
            StopCoroutine(_randomMoveCoroutine);
        }

        _randomMoveCoroutine = StartCoroutine(RandomMove());
    }

    public void Reset()
    {
        var index = GameManager.Instance.CurrentNpcMaskIndex;
        _mask?.ApplyMask(index > 0 ? (PlayerMaskType)index : PlayerMaskType.Mask1);
    }

    protected override void OnDestroy()
    {
        if (_randomMoveCoroutine != null)
        {
            StopCoroutine(_randomMoveCoroutine);
        }
    }
}
