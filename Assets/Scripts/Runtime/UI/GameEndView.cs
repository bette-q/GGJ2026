using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameEndView : BaseMono
{
    private Button _reStartBtn;
    private Button _quitBtn;
    
    protected override void InitComponent()
    {
        _reStartBtn = gameObject.GetChildComponent<Button>("ReStartBtn");
        _quitBtn = gameObject.GetChildComponent<Button>("QuitBtn");

        _reStartBtn.onClick.AddListener(() =>
        {
            _gameManager.UIRoot.OpenView<MainView>();
            _npcManager.Spawn();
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
