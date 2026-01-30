using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillMgr : BaseMono
{
    private int _energy;
    private Player _player;

    protected override void InitEvent()
    {
        AddEvent(EventKey.MaskMatchType, OnMaskMatch);
    }

    private void OnMaskMatch(object obj)
    {
        if (_player?.IsPlayer1 != true) return;
        var type = (MaskMatchType)obj;
        var energy = type switch
        {
            MaskMatchType.Perfect => 20,
            MaskMatchType.Good => 8,
            _ => 0
        };
        _energy += energy;
        _energy = Mathf.Clamp(_energy, 0, 100);
    }

    public void SetData(Player player)
    {
        _player = player;
    }

    public void ResetData()
    {
        _energy = 0;
        _energy = _gameSetting.maxEnergy;
    }

    private NPC GetNearestNpc()
    {
        var maxDistance = _gameSetting.p1PrimaryDistance;
        NPC res = null;
        var minDistance = float.MaxValue;
        var playerPos = _player.transform.position;

        foreach (var npc in _npcManager.NpcPool)
        {
            if (npc is null || !npc.gameObject.activeSelf)
                continue;

            var distance = Vector3.Distance(playerPos, npc.transform.position);
            if (distance <= maxDistance && distance < minDistance)
            {
                minDistance = distance;
                res = npc;
            }
        }

        return res;
    }

    public void OnP1PrimarySkill()
    {
        if (_energy < _gameSetting.maxEnergy) return;
        var npc = GetNearestNpc();
        if (npc is null) return;
        _energy = 0;
        npc.transform.localScale = Vector3.one * 2f;
    }
}