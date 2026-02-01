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
    private Coroutine _countDownCoroutine;
    private bool _isTimerEnding;

    private SkillInfo _p1SkillInfo;
    private SkillInfo _p2SkillInfo;

    private Image _progressBar;
    private GameObject _energyAnim;

    protected override void InitComponent()
    {
        _countDown = gameObject.GetChildComponent<TMP_Text>("Timer/TimerText");
        _progressBar = gameObject.GetChildComponent<Image>("ProgressBg/progress");
        _energyAnim = gameObject.GetChildGameObject("ProgressBg/EnergyAnim");
        _p1SkillInfo = new SkillInfo(gameObject.GetChildGameObject("P1/Skill"));
        _p2SkillInfo = new SkillInfo(gameObject.GetChildGameObject("P2/Skill"));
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

        if (_countDownCoroutine != null)
        {
            StopCoroutine(_countDownCoroutine);
        }

        _countDownCoroutine = StartCoroutine(CountDownCoroutine());
        OnEnergyChange(0);
    }

    private IEnumerator CountDownCoroutine()
    {
        _countDown.SetText(_countDownTime.ToString());

        while (_countDownTime > 0)
        {
            yield return new WaitForSeconds(1f);
            _countDownTime--;
            _countDown.SetText(_countDownTime.ToString());
        }

        _isTimerEnding = true;
        _gameManager.ChangeState(GameState.GameOver);
        _npcManager.SetEndPause(true);
        yield return new WaitForSeconds(_gameSetting.waitEndTime);
        _npcManager.SetEndPause(false);
        var view = _gameManager.UIRoot.OpenView<GameEndView>();
        view.SetData(false);
        _countDownCoroutine = null;
        _isTimerEnding = false;
    }

    private void OnGameEnd(object obj)
    {
        FMODManager.Instance?.HardRestartToIntro();
        if (_countDownCoroutine != null && !_isTimerEnding)
        {
            StopCoroutine(_countDownCoroutine);
            _countDownCoroutine = null;
        }
    }

    private void OnEnergyChange(object obj)
    {
        var value = (int)obj;
        _progressBar.fillAmount = Mathf.Clamp(value / (float)_gameSetting.maxEnergy, 0, 1);
        if (_energyAnim != null)
        {
            _energyAnim.SetActive(value >= _gameSetting.maxEnergy);
        }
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
            _mask2 = root.GetChildComponent<Image>("Mask2");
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
