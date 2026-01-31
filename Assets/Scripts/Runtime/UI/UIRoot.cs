using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UIRoot : BaseMono
{
    private List<BaseMono> _uiviews = new List<BaseMono>();
    protected override void InitComponent()
    {
        for (var i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            var view = child.GetComponent<BaseMono>();
            _uiviews.Add(view);
        }
    }

    protected override void OnInit()
    {
        OpenView<MenuView>();
        _gameManager.ChangeState(GameState.None);
    }

    public T OpenView<T>() where T : BaseMono
    {
        T res = null;
        foreach (var view in _uiviews)
        {
            if (view == null) continue;
            var active = view is T;
            if (active)
            {
                res = view as T;
            }
            view.gameObject.SetActive(active);
        }
        return res;
    }

    public T GetView<T>() where T : BaseMono
    {
        foreach (var view in _uiviews)
        {
            if (view is T target)
                return target;
        }
        return null;
    }

}