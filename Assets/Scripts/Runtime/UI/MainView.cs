using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainView : BaseMono
{
    private TMP_Text _countDown;

    private int _countDownTime;
    private const string CountDownTimer = "CountDown";

    protected override void InitComponent()
    {
        _countDown = gameObject.GetChildComponent<TMP_Text>("Timer/TimerText");
    }

    protected override void InitEvent()
    {
        AddEvent(EventKey.EnergyChange, OnEnergyChange);
        AddEvent(EventKey.GameStart, OnGameStart);
        AddEvent(EventKey.GameEnd, OnGameEnd);
    }

    private void OnGameStart(object obj)
    {
        _gameManager.SetGameStartTime();
        _countDownTime = _gameSetting.roundDuration;
        _timerManager.StopTimer(CountDownTimer);
        TimerManager.Instance.CreateTimer(CountDownTimer, 1, (dt) =>
        {
            _countDownTime--;
            _countDown.SetText(_countDownTime.ToString());
        }, _countDownTime);
        _countDown.SetText(_countDownTime.ToString());
    }

    private void OnGameEnd(object obj)
    {
        _timerManager.StopTimer(CountDownTimer);
    }

    private void OnEnergyChange(object num)
    {
    }
}