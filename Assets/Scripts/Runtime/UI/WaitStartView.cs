using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaitStartView : BaseMono
{
    protected override void InitComponent()
    {
        gameObject.GetChildComponent<Button>("BtnStart").onClick.AddListener(() =>
        {
            _gameManager.UIRoot.OpenView<MainView>();
            _gameManager.ChangeState(GameState.Gameplay);
            FMODManager.Instance?.TransitionToMainMx();
        });
    }
}