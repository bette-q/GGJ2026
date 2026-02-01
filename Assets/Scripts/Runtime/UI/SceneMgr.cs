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
        FMODManager.MarkerHit += OnMarkerHit;
    }

    private void OnMarkerHit(string markerName, int positionMs)
    {
        if (markerName != "Stage2")
        {
            return;
        }

        EventMgr.TriggerEvent(EventKey.ChangeMusicTempo);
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

    protected override void OnDestroy()
    {
        FMODManager.MarkerHit -= OnMarkerHit;
        base.OnDestroy();
    }

}
