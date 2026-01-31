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

    private SkillInfo _p1SkillInfo;
    private SkillInfo _p2SkillInfo;

    protected override void InitComponent()
    {
        _countDown = gameObject.GetChildComponent<TMP_Text>("Timer/TimerText");
        _p1SkillInfo = new SkillInfo(gameObject.GetChildGameObject("P1"));
        _p2SkillInfo = new SkillInfo(gameObject.GetChildGameObject("P2"));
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

    private void OnEnergyChange(object obj)
    {
    }

    private void Update()
    {
        if (_npcManager.Player1 is not null)
        {
            _p1SkillInfo.Update(_npcManager.Player1.SkillMgr.GetP1SecondaryCd());
        }

        if (_npcManager.Player2 is not null)
        {
            _p2SkillInfo.Update(_npcManager.Player2.SkillMgr.GetP2PrimaryCd());
        }
    }

    private class SkillInfo
    {
        public SkillInfo(GameObject root)
        {
            _mask1 = root.GetChildComponent<Image>("Mask1");
            _mask2 = root.GetChildComponent<Image>("Mask1");
            _cd = root.GetChildComponent<TMP_Text>("Cd");
        }

        public void Update(float time)
        {
            var isCd = time > 0;
            _mask1.gameObject.SetActive(!isCd);
            _mask2.gameObject.SetActive(isCd);
            _cd.gameObject.SetActive(isCd);
            if (isCd)
            {
                _cd.SetText(Mathf.CeilToInt(time).ToString());
            }
        }

        private Image _mask1;
        private Image _mask2;
        private TMP_Text _cd;
    }
}