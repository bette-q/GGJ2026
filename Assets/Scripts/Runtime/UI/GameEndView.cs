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
            _gameManager.UIRoot.OpenView<WaitStartView>();
            _npcManager.Spawn();
            _gameManager.ChangeState(GameState.BeforeGameStart);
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

    public void SetData(bool isSuccessP1)
    {
        
    }
}
