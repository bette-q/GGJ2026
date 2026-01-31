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

    public bool IsLeft => _isLeft;
    public bool IsScapegoat => _isScapegoat;

    protected override void InitComponent()
    {
        _mask = gameObject.GetComponent<Mask>();
    }

    public PlayerMaskType GetMaskType()
    {
        return _mask.CurMaskType;
    }

    protected override void OnInit()
    {
        _isLeft = true;
    }

    public void SetData(Bounds bounds)
    {
        _bounds = bounds;
        _isScapegoat = false;
        _mask.Reset();
        StartCoroutine(RandomMove());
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
            var delay = 0f;
            yield return new WaitForSeconds(_waitTime);
            var moveDistance = Random.Range(_gameSetting.npcMinSingleMovementDistance,
                _gameSetting.npcMaxSingleMovementDistance);
            var randomDirection = Random.insideUnitCircle.normalized;
            var newPos = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0) * moveDistance;
            newPos.x = Mathf.Clamp(newPos.x, _bounds.min.x, _bounds.max.x);
            newPos.y = Mathf.Clamp(newPos.y, _bounds.min.y, _bounds.max.y);
            newPos.z = transform.position.z;
            _targetPos = newPos;

            var nextIsLeft = _targetPos.x < transform.position.x;
            if (nextIsLeft != _isLeft)
            {
                delay = _mask.SetDirection(nextIsLeft);
                _isLeft = nextIsLeft;
            }

            if (delay > 0)
            {
                yield return new WaitForSeconds(delay);
            }
            _isMoving = true;
        }
    }

    void Update()
    {
        if (!_isMoving) return;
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
        _mask.Reset();
        StopCoroutine(RandomMove());
        StartCoroutine(RandomMove());
    }
}