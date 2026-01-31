using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuView : BaseMono
{
    private Button _startBtn;
    private Button _quitBtn;
    private Slider _volume;


    protected override void InitComponent()
    {
        _startBtn = gameObject.GetChildComponent<Button>("StartBtn");
        _quitBtn = gameObject.GetChildComponent<Button>("QuitBtn");
        _volume = gameObject.GetChildComponent<Slider>("Volume");
        _volume.maxValue = 1;
        _volume.minValue = 0;
        _startBtn.onClick.AddListener(() =>
        {
            FMODManager.Instance?.TransitionToIntro();
            var view= _gameManager.UIRoot.OpenView<StoryView>();
            view?.Play();
        });
        _quitBtn.onClick.AddListener(() =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
        });
        _volume.onValueChanged.AddListener((value) =>
        {
            _gameSetting.volume = value;
            FMODManager.Instance?.SetMasterVolume(value);
        });
    }

    protected override void OnInit()
    {
        _volume.value = Mathf.Clamp(_gameSetting.volume, 0, 1);
        FMODManager.Instance?.SetMasterVolume(_volume.value);
    }
}
