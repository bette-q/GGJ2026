using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainView : BaseMono
{
 


    protected override void InitEvent()
    {
        AddEvent(EventKey.EnergyChange, OnEnergyChange);
    }

    private void OnEnergyChange(object num)
    {
        var value = (int)num;
        Debug.Log(value);
    }
}