using System;
using UnityEngine;

public class BaseMono : MonoBehaviour
{
    protected GameSetting _gameSetting;
    protected GameManager _gameManager;
    protected TimerManager _timerManager;
    protected NPCManager _npcManager;

    protected virtual void InitEvent()
    {
    }

    protected virtual void InitComponent()
    {
    }

    protected virtual void OnInit()
    {
    }

    protected virtual void Awake()
    {
        _gameSetting = GameSettings.GameSetting;
        _gameManager = GameManager.Instance;
        _timerManager = TimerManager.Instance;
        _npcManager = GameManager.NpcManager;

        InitComponent();
        InitEvent();
        OnInit();
    }

    protected void AddEvent(string eventKey, Action<object> callback)
    {
        EventMgr.AddEvent(eventKey, this, callback);
    }

    protected void TriggerEvent(string eventKey, object param = null)
    {
        EventMgr.TriggerEvent(eventKey, param);
    }


    protected virtual void OnDestroy()
    {
        EventMgr.RemoveAll(this);
    }
}