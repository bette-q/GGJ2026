using System.Collections;
using UnityEngine;

public sealed class NPCEventListener : BaseMono
{
    [SerializeField] private float markerLeadMs = 100f;
    [SerializeField] private float switchLeadMs = 30f;

    private NPC _npc;
    private Mask _mask;
    private Coroutine _switchRoutine;

    protected override void InitComponent()
    {
        _npc = GetComponent<NPC>();
        _mask = GetComponent<Mask>();
    }

    protected override void InitEvent()
    {
        AddEvent(EventKey.NpcSwitchMask, OnNpcSwitchMask);
    }

    private void OnNpcSwitchMask(object obj)
    {
        if (_npc == null || _mask == null) return;
        if (_npc.IsScapegoat) return;
        if (obj is not PlayerMaskType maskType) return;

        if (_switchRoutine != null)
        {
            StopCoroutine(_switchRoutine);
        }

        _switchRoutine = StartCoroutine(SwitchAfterDelay(maskType));
    }

    private IEnumerator SwitchAfterDelay(PlayerMaskType maskType)
    {
        var delayMs = Mathf.Max(0f, markerLeadMs - switchLeadMs);

        var delay = delayMs / 1000f;
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        _mask.ApplyMask(maskType);
        //Debug.Log($"NPC {name} applied mask: {maskType} after {delayMs:0}ms");
        _switchRoutine = null;
    }
}
