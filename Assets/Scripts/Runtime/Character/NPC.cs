using System.Collections;
using UnityEngine;

public class NPC : BaseMono
{
    private Bounds _bounds;
    private Vector3 _targetPos;
    private float _waitTime;
    private bool _isMoving = false;
    private bool _isScapegoat;
    private Movement _movement;

    private bool _isLeft;
    public bool IsLeft => _isLeft;

    public bool IsScapegoat => _isScapegoat;


    protected override void InitComponent()
    {
        _movement = gameObject.GetComponent<Movement>();
    }

    protected override void InitEvent()
    {
        AddEvent(EventKey.NpcSwitchMask, OnSwitchMask);
        AddEvent(EventKey.PlayerSwitchMask, OnPlayerSwitchMask);
    }

    protected override void OnInit()
    {
        _isLeft = true;
    }

    public void SetData(Bounds bounds)
    {
        _bounds = bounds;
        _isScapegoat = false;
        StartCoroutine(RandomMove());
    }

    public void SetScapegoat(bool isScapegoat)
    {
        _isScapegoat = isScapegoat;
    }

    private void OnPlayerSwitchMask(object obj)
    {
        if (!_isScapegoat) return;
        var maskName = obj as string;
        Debug.Log($"信徒切换了面具{maskName}");
    }

    private void OnSwitchMask(object obj)
    {
        if (_isScapegoat) return;
        var maskName = obj as string;
        Debug.Log($"NPC切换了面具{maskName}");
    }

    IEnumerator RandomMove()
    {
        while (true)
        {
            _waitTime = Random.Range(_gameSetting.npcMinWaitTime, _gameSetting.npcMaxWaitTime);
            yield return new WaitForSeconds(_waitTime);
            var moveDistance = Random.Range(_gameSetting.npcMinSingleMovementDistance,
                _gameSetting.npcMaxSingleMovementDistance);
            var randomDirection = Random.insideUnitCircle.normalized;
            var newPos = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0) * moveDistance;
            newPos.x = Mathf.Clamp(newPos.x, _bounds.min.x, _bounds.max.x);
            newPos.y = Mathf.Clamp(newPos.y, _bounds.min.y, _bounds.max.y);
            newPos.z = transform.position.z;
            _targetPos = newPos;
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
        StopCoroutine(RandomMove());
        StartCoroutine(RandomMove());
    }
}