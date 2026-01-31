using UnityEngine;

public sealed class NPCEventListener : BaseMono
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private string beatMarkerName = "beats";

    [SerializeField] private Material[] beatMaterials = new Material[3];
    //[SerializeField] private GameObject NPC;

    protected override void Awake()
    {
        base.Awake();
        targetRenderer = GetComponent<Renderer>();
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
        if (markerName == beatMarkerName)
        {
            if (targetRenderer == null || beatMaterials == null || beatMaterials.Length == 0)
            {
                Debug.LogWarning("Beat received but materials or renderer are not assigned.");
                return;
            }

            TriggerEvent(EventKey.NpcSwitchMask,Extensions.RandomOne());
            
            var index = Random.Range(0, beatMaterials.Length);
            var material = beatMaterials[index];
            if (material != null)
            {
                targetRenderer.sharedMaterial = material;
                Debug.Log("index: " + index);
            }

            GameManager.Instance.SetCurrentNpcMaskIndex(index);
        }
    }
}
