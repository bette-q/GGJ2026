using System.Collections;
using UnityEngine;

public sealed class NPCEventListener : BaseMono
{
    private NPC _npc;
    private Mask _mask;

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

        _mask.ApplyMask(maskType);
    }
}
