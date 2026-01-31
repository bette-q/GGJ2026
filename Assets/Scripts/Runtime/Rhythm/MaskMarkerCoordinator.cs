using System;
using UnityEngine;

public sealed class MaskMarkerCoordinator : BaseMono
{
    public struct MaskSwitchPayload
    {
        public PlayerMaskType MaskType;
        public bool Immediate;
    }

    private const string MaskMarkerPrefix = "Mask";
    private const string BeatMarkerPrefix = "Beat";

    [SerializeField] private bool useBeatMarkerForTesting = false;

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
        if (!IsTargetMarker(markerName))
        {
            return;
        }

        Debug.Log($"Marker received: {markerName} @ {positionMs}ms");
        TriggerMaskSwitch();
    }

    private void OnMaskSwitchRequest(object obj)
    {
        TriggerMaskSwitch();
    }

    private void TriggerMaskSwitch()
    {
        var currentIndex = _gameManager.CurrentNpcMaskIndex;
        var nextIndex = UnityEngine.Random.Range(0, 3);
        if (currentIndex >= 0 && nextIndex == currentIndex)
        {
            nextIndex = (nextIndex + 1 + UnityEngine.Random.Range(0, 2)) % 3;
        }

        var maskType = (PlayerMaskType)nextIndex;
        _gameManager.SetCurrentNpcMaskIndex((int)maskType);
        var payload = new MaskSwitchPayload
        {
            MaskType = maskType,
            Immediate = useBeatMarkerForTesting
        };
        TriggerEvent(EventKey.NpcSwitchMask, payload);
    }

    private bool IsTargetMarker(string markerName)
    {
        if (string.IsNullOrWhiteSpace(markerName))
        {
            return false;
        }

        var parts = markerName.Split(' ');
        var prefix = useBeatMarkerForTesting ? BeatMarkerPrefix : MaskMarkerPrefix;
        return string.Equals(parts[0], prefix, StringComparison.OrdinalIgnoreCase);
    }
}
