using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneMgr : BaseMono
{
    private Animation _animation;

    protected override void InitComponent()
    {
        _animation = gameObject.GetChildComponent<Animation>("AmbientLight");
        OnGameStart(null);
    }

    protected override void InitEvent()
    {
        AddEvent(EventKey.GameStart, OnGameStart);
        AddEvent(EventKey.ChangeMusicTempo, OnChangeMusicTempo);
    }

    private void OnChangeMusicTempo(object obj)
    {
        var state = _animation["Intense"];
        state.wrapMode = WrapMode.Loop;
        _animation.Play("Intense");
    }

    private void OnGameStart(object obj)
    {
        var state = _animation["Normal"];
        state.wrapMode = WrapMode.Loop;
        _animation.Play("Normal");
    }

}