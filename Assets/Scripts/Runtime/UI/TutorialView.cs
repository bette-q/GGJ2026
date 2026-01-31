using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialView : BaseMono
{
    protected override void InitComponent()
    {
        gameObject.GetChildComponent<Button>("TutorialPanel/CloseBtn").onClick.AddListener(() =>
        {
            _gameManager.UIRoot.OpenView<WaitStartView>();
        });
    }
}
