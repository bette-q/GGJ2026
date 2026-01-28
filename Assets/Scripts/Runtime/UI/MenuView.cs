using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuView : BaseMono
{
    private Button _startBtn;
    private Button _quitBtn;


    protected override void InitComponent()
    {
        _startBtn = gameObject.GetChildComponent<Button>("StartBtn");
        _quitBtn = gameObject.GetChildComponent<Button>("QuitBtn");
        _startBtn.onClick.AddListener(() =>
        {
            _gameManager.UIRoot.OpenMainView();
        });
        _quitBtn.onClick.AddListener(() =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
        });
    }
}