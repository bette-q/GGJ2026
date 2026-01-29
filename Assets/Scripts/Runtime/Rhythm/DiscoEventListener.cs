using UnityEngine;

public sealed class DiscoEventListener : MonoBehaviour
{
    [SerializeField] private string beatMarkerName = "beats";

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
        //todo
    }
}
