using System;
using UnityEngine;

public sealed class MaskMarkerCoordinator : BaseMono
{
    private const string MaskMarkerPrefix = "Mask";

    protected override void InitEvent()
    {
        AddEvent(EventKey.NpcSwitchMaskRequest, OnMaskSwitchRequest);
    }

    private void OnEnable()
    {
        FMODManager.MarkerHit += OnMarkerHit;
    }

    private void OnDisable()
    {
        FMODManager.MarkerHit -= OnMarkerHit;
    }

    private void OnMarkerHit(string markerName, int positionMs)
    {
        if (!IsMaskMarker(markerName))
        {
            return;
        }

        Debug.Log($"Mask marker received: {markerName} @ {positionMs}ms");
        TriggerMaskSwitch();
    }

    private void OnMaskSwitchRequest(object obj)
    {
        TriggerMaskSwitch();
    }

    private void TriggerMaskSwitch()
    {
        var maskType = (PlayerMaskType)UnityEngine.Random.Range(0, 3);
        _gameManager.SetCurrentNpcMaskIndex((int)maskType);
        TriggerEvent(EventKey.NpcSwitchMask, maskType);
        Debug.Log($"Mask switch broadcast: {maskType}");
    }

    private static bool IsMaskMarker(string markerName)
    {
        if (string.IsNullOrWhiteSpace(markerName))
        {
            return false;
        }

        var parts = markerName.Split(' ');
        return string.Equals(parts[0], MaskMarkerPrefix, StringComparison.OrdinalIgnoreCase);
    }
}
