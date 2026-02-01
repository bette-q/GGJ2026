using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance => _instance ??= GameObject.Find("GameManager").GetComponent<GameManager>();
    public static NPCManager NpcManager => _npcManager ??= GameObject.Find("GameManager").GetComponent<NPCManager>();
    public UIRoot UIRoot => _uiRoot ??= GameObject.Find("UIRoot").GetComponent<UIRoot>();
    public GameState CurGameState { get; private set; }

    private UIRoot _uiRoot;
    private static GameManager _instance;
    private static NPCManager _npcManager;
    public int CurrentNpcMaskIndex { get; private set; } = -1;
    public float GameStartTime { get; private set; }

    private void Awake()
    {
        Screen.SetResolution(1920, 1080, false);  // 设置你想要的初始大小
        Screen.fullScreenMode = FullScreenMode.Windowed;
    }

    private void Start()
    {
        Camera.main.transparencySortMode = TransparencySortMode.CustomAxis;
        Camera.main.transparencySortAxis = new Vector3(0, 1, 0);
    }

    public void SetCurrentNpcMaskIndex(int maskIndex)
    {
        CurrentNpcMaskIndex = maskIndex;
    }

    public void SetGameStartTime()
    {
        GameStartTime = Time.time;
    }


    public void ChangeState(GameState newState)
    {
        CurGameState = newState;
        if (CurGameState == GameState.Gameplay)
        {
            FMODManager.Instance?.SetMasterVolume(GameSettings.GameSetting.volume);
            EventMgr.TriggerEvent(EventKey.GameStart);
        }
        else if (CurGameState == GameState.GameOver)
        {
            FMODManager.Instance?.TransitionToIntro();
            EventMgr.TriggerEvent(EventKey.GameEnd);
        }
    }
}