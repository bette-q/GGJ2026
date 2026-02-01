using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : BaseMono
{
    private Bounds _bounds;
    private Transform _npcRoot;
    private List<NPC> _npcPool = new();
    private List<NPC> _scapegoats = new();
    private Transform _moveRange;

    private Player _player1;
    private Player _player2;

    public List<NPC> NpcPool => _npcPool;
    public Player Player2 => _player2;
    public Player Player1 => _player1;

    public List<NPC> Scapegoats => _scapegoats;



    protected override void InitComponent()
    {
        _npcRoot = new GameObject("NPCRoot").transform;
        _npcRoot.localPosition = Vector3.zero;
        _moveRange = GameObject.Find("MovementRange").transform;
        DontDestroyOnLoad(_npcRoot);
    }

    private Vector3 GetRandomPosition()
    {
        var randomX = Random.Range(_bounds.min.x, _bounds.max.x);
        var randomY = Random.Range(_bounds.min.y, _bounds.max.y);
        return new Vector3(randomX, randomY, _moveRange.position.z);
    }

    public void Spawn()
    {
        var npcPrefab = Resources.Load<GameObject>("Prefabs/NPC");
        var count = Random.Range(_gameSetting.minNpcCount, _gameSetting.maxNpcCount);
        Debug.Log($"count========{count}");
        _bounds = _moveRange.GetComponent<Collider2D>().bounds;

        foreach (var npc in _npcPool)
        {
            npc.gameObject.SetActive(false);
        }

        for (var i = 0; i < count; i++)
        {
            GameObject npc;
            if (i < _npcPool.Count)
            {
                var npcComp = _npcPool[i];
                npc = npcComp.gameObject;
                npc.SetActive(true);
                npcComp.ResetMovement();
            }
            else
            {
                npc = Instantiate(npcPrefab, _npcRoot);
                var npcComponent = npc.GetComponent<NPC>();
                npcComponent.SetData(_bounds);
                _npcPool.Add(npcComponent);
            }

            npc.transform.position = GetRandomPosition();
        }

        _scapegoats.Clear();
        for (var i = 0; i < _gameSetting.p2ScapegoatCount; i++)
        {
            var npc = _npcPool[i];
            npc.SetScapegoat(true);
            _scapegoats.Add(npc);
        }
        
        var playerPrefab = Resources.Load<GameObject>("Prefabs/Player");
        if (_player1 is null)
        {
            var p1 = Instantiate(playerPrefab, _npcRoot);
            _player1 = p1.GetComponent<Player>();
            _player1.SetData(true);
        }

        if (_player2 is null)
        {
            var p2 = Instantiate(playerPrefab, _npcRoot);
            _player2 = p2.GetComponent<Player>();
            _player2.SetData(false);
        }

        _player1.transform.position = GetRandomPosition();
        _player2.transform.position = GetRandomPosition();
        _player1.ResetData();
        _player2.ResetData();
    }

    public void SetNpcDim(bool isDim)
    {
        var alpha = isDim ? _gameSetting.npcDimAlpha : 1f;
        foreach (var npc in _npcPool)
        {
            if (npc is null || !npc.gameObject.activeSelf)
            {
                continue;
            }

            var spriteRenderers = npc.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var sr in spriteRenderers)
            {
                var color = sr.color;
                color.a = alpha;
                sr.color = color;
            }
        }
    }
}
