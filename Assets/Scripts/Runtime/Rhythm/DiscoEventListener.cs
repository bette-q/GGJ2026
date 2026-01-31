using UnityEngine;

public sealed class DiscoEventListener : MonoBehaviour
{
    [SerializeField] private string beatMarkerName = "Beat";
    [SerializeField] private GameObject lightMask;
    private bool _isLightMaskOn;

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
        if (markerName != beatMarkerName)
        {
            return;
        }

        OnBeat(positionMs);
    }

    private void OnBeat(int positionMs)
    {
        _isLightMaskOn = !_isLightMaskOn;
        if (lightMask != null)
        {
            lightMask.SetActive(_isLightMaskOn);
        }
    }
}
