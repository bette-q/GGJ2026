using System.Collections;
using UnityEngine;

public class NPC : BaseMono
{
    private Bounds _bounds;
    private Vector3 _targetPos;
    private float _waitTime;
    private bool _isMoving = false;
    private bool _isScapegoat;
    private Mask _mask;
    private bool _isLeft;
    
    private bool _isStopped = false; 
    private Coroutine _randomMoveCoroutine;

    public bool IsLeft => _isLeft;
    public bool IsScapegoat => _isScapegoat;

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

    IEnumerator RandomMove()
    {
        while (true)
        {
            _waitTime = Random.Range(_gameSetting.npcMinWaitTime, _gameSetting.npcMaxWaitTime);
            float elapsedWaitTime = 0f;
            
            while (elapsedWaitTime < _waitTime)
            {
                if (!_isStopped)
                {
                    elapsedWaitTime += Time.deltaTime;
                }
                yield return null;
            }
            
            var moveDistance = Random.Range(_gameSetting.npcMinSingleMovementDistance,
                _gameSetting.npcMaxSingleMovementDistance);
            var randomDirection = Random.insideUnitCircle.normalized;
            var newPos = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0) * moveDistance;
            newPos.x = Mathf.Clamp(newPos.x, _bounds.min.x, _bounds.max.x);
            newPos.y = Mathf.Clamp(newPos.y, _bounds.min.y, _bounds.max.y);
            newPos.z = transform.position.z;
            _targetPos = newPos;

            var nextIsLeft = _targetPos.x < transform.position.x;
            var delay = 0f;
            
            if (nextIsLeft != _isLeft)
            {
                delay = _mask.SetDirection(nextIsLeft);
                _isLeft = nextIsLeft;
            }

            if (delay > 0)
            {
                float elapsedDelay = 0f;
                while (elapsedDelay < delay)
                {
                    if (!_isStopped)
                    {
                        elapsedDelay += Time.deltaTime;
                    }
                    yield return null;
                }
            }

            if (!_isStopped)
            {
                _isMoving = true;
            }
        }
    }

    void Update()
    {
        if (!_isMoving || _isStopped) return;
        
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
        _mask.Reset();
        
        if (_randomMoveCoroutine != null)
        {
            StopCoroutine(_randomMoveCoroutine);
        }
        
        _randomMoveCoroutine = StartCoroutine(RandomMove());
    }

    protected override void OnDestroy()
    {
        if (_randomMoveCoroutine != null)
        {
            StopCoroutine(_randomMoveCoroutine);
        }
    }
}
