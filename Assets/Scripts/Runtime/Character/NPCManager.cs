using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : BaseMono
{
    private static readonly int MainColor = Shader.PropertyToID("_MainColor");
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
        if (npcPrefab == null)
        {
            return;
        }

        var count = Random.Range(_gameSetting.minNpcCount, _gameSetting.maxNpcCount);
        _bounds = _moveRange.GetComponent<Collider2D>().bounds;

        while (_npcPool.Count > count)
        {
            int lastIndex = _npcPool.Count - 1;
            var npc = _npcPool[lastIndex];
            _npcPool.RemoveAt(lastIndex);

            if (npc != null && npc.gameObject != null)
            {
                Destroy(npc.gameObject);
            }
        }

        while (_npcPool.Count < count)
        {
            var npc = Instantiate(npcPrefab, _npcRoot);
            var npcComponent = npc.GetComponent<NPC>();
            npcComponent.SetData(_bounds);
            _npcPool.Add(npcComponent);
        }

        for (var i = 0; i < count; i++)
        {
            var npc = _npcPool[i];
            npc.gameObject.SetActive(true);
            npc.transform.position = GetRandomPosition();
            npc.Reset();
            npc.ResetMovement();
            npc.SetScapegoat(false);
        }

        _scapegoats.Clear();
        int scapegoatCount = Mathf.Min(_gameSetting.p2ScapegoatCount, count);
        for (var i = 0; i < scapegoatCount; i++)
        {
            var npc = _npcPool[i];
            npc.SetScapegoat(true);
            _scapegoats.Add(npc);
        }

        var playerPrefab = Resources.Load<GameObject>("Prefabs/Player");

        if (_player1 == null)
        {
            var p1 = Instantiate(playerPrefab, _npcRoot);
            _player1 = p1.GetComponent<Player>();
            _player1.SetData(true, _bounds);
            p1.name = "Player1";
        }

        if (_player2 == null)
        {
            var p2 = Instantiate(playerPrefab, _npcRoot);
            _player2 = p2.GetComponent<Player>();
            _player2.SetData(false, _bounds);
            p2.name = "Player2";
        }

        _player1.transform.position = GetRandomPosition();
        _player2.transform.position = GetRandomPosition();
        _player1.ResetData();
        _player2.ResetData();
    }

    public void SetNpcDim(bool isDim)
    {
        var tint = isDim ? _gameSetting.npcDimAlpha : 1f;
        var color = new Color(tint, tint, tint, 1f);
    
        foreach (var npc in _npcPool)
        {
            if (npc is null || !npc.gameObject.activeSelf)
            {
                continue;
            }
            var renderers = npc.GetComponentsInChildren<MeshRenderer>(true);
            foreach (var mr in renderers)
            {
                mr.material.color = color;
                mr.material.SetColor(MainColor, color);
            }
        }
    }

    public void SetEndPause(bool isPaused)
    {
        SetNpcDim(isPaused);
        TriggerEvent(EventKey.NpcStopMove, isPaused);
    }
}

