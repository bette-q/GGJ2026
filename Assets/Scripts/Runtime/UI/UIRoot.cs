using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UIRoot : BaseMono
{
    private GameObject _menuView;
    private GameObject _mainView;
    private GameObject _gameEndView;

    protected override void InitComponent()
    {
        base.InitComponent();
        _menuView = gameObject.GetChildGameObject("MenuView");
        _mainView = gameObject.GetChildGameObject("MainView");
        _gameEndView = gameObject.GetChildGameObject("GameEndView");
    }

    protected override void OnInit()
    {
        OpenView(nameof(MenuView));
    }

    public void OpenView(string key)
    {
        _mainView.SetActive(key == nameof(MainView));
        _menuView.SetActive(key == nameof(MenuView));
        _gameEndView.SetActive(key == nameof(GameEndView));
    }
}