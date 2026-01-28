using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UIRoot : BaseMono
{
    private GameObject _menuView;
    private GameObject _mainView;
    
    protected override void InitComponent()
    {
        base.InitComponent();
        _menuView = gameObject.GetChildGameObject("UIMenuView");
        _mainView=  gameObject.GetChildGameObject("UIMainView");
    }

    public void OpenMainView()
    {
        _mainView.SetActive(true);
        _menuView.SetActive(false);
    }
    
}