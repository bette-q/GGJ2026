using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillMgr : BaseMono
{
    private int _energy;
    private Player _player;

    private float _p1SecondaryLastUseTime = float.MinValue;
    private float _p2PrimaryLastUseTime = float.MinValue;

    private Coroutine _p1SecondaryCoroutine;

    public int Energy
    {
        get => _energy;
        set
        {
            _energy = Mathf.Clamp(value, 0, _gameSetting.maxEnergy);
            TriggerEvent(EventKey.EnergyChange, _energy);
        }
    }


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
        Energy += energy;
    }

    public void SetData(Player player)
    {
        _player = player;
    }

    public void ResetData()
    {
        Energy = 0;

        _p1SecondaryLastUseTime = float.MinValue;
        _p2PrimaryLastUseTime = float.MinValue;

        if (_p1SecondaryCoroutine != null)
        {
            StopCoroutine(_p1SecondaryCoroutine);
            _p1SecondaryCoroutine = null;
        }
    }

    private bool IsSkillOnCooldown(float lastUseTime, float cooldownTime)
    {
        return Time.time - lastUseTime < cooldownTime;
    }

    private float GetSkillRemainingCooldown(float lastUseTime, float cooldownTime)
    {
        var elapsed = Time.time - lastUseTime;
        return Mathf.Max(0, cooldownTime - elapsed);
    }

    private (NPC, float) GetNearestNpc()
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

        return (res, minDistance);
    }

    /// <summary>
    /// Lift the mask
    /// </summary>
    public void OnP1PrimarySkill()
    {
        if (Energy < _gameSetting.maxEnergy) return;

        var p2 = _npcManager.Player2;
        var playerPos = _player.transform.position;
        var player2Distance = Vector3.Distance(playerPos, p2.transform.position);
        var (nearestNpc, npcDistance) = GetNearestNpc();
        if (player2Distance <= _gameSetting.p1PrimaryDistance &&
            (nearestNpc == null || player2Distance < npcDistance))
        {
            var left = p2.SkillMgr.GetP2PrimaryCd();
            var count = _npcManager.Scapegoats.Count;
            if (Time.time - _gameManager.GameStartTime < _gameSetting.p2AutoPrimaryTime && left <= 0 && count > 0)
            {
                var npc = p2.SkillMgr.OnP2PrimarySkill(true);
                npc.Mask.BeCaught();
                _player.Catch(npc.transform.position.x);
            }
            else
            {
                FMODManager.Instance?.PlayCatchCorrectSound();
                p2.BeCaught();
                _player.Catch(p2.transform.position.x);
            }
        }
        else if (nearestNpc != null)
        {
            FMODManager.Instance?.PlayCatchWrongSound();
            nearestNpc.SetScapegoat(false);
            nearestNpc.Mask.BeCaught();
            _player.Catch(nearestNpc?.transform.position.x);
        }
        else
        {
            _player.Catch(null);
        }

        Energy = 0;
    }

    public void CatchEnd()
    {
    }

    /// <summary>
    /// NpcSwitchMask
    /// </summary>
    public void OnP1SecondarySkill()
    {
        if (IsSkillOnCooldown(_p1SecondaryLastUseTime, _gameSetting.p1SecondaryCd))
        {
            var remaining = GetSkillRemainingCooldown(_p1SecondaryLastUseTime, _gameSetting.p1SecondaryCd);
            return;
        }

        if (_p1SecondaryCoroutine != null)
        {
            StopCoroutine(_p1SecondaryCoroutine);
        }

        _p1SecondaryCoroutine = StartCoroutine(P1SecondarySkillCoroutine());

        _p1SecondaryLastUseTime = Time.time;
    }


    private IEnumerator P1SecondarySkillCoroutine()
    {
        TriggerEvent(EventKey.NpcStopMove, true);
        yield return new WaitForSeconds(_gameSetting.p1SecondaryDurationTime);
        TriggerEvent(EventKey.NpcStopMove, false);
        _p1SecondaryCoroutine = null;
    }

    /// <summary>
    /// Swap positions
    /// </summary>
    public NPC OnP2PrimarySkill(bool convert = false)
    {
        if (IsSkillOnCooldown(_p2PrimaryLastUseTime, _gameSetting.p2AutoPrimaryTime))
        {
            var remaining = GetSkillRemainingCooldown(_p2PrimaryLastUseTime, _gameSetting.p2AutoPrimaryTime);
            return null;
        }

        if (_npcManager.Scapegoats.Count == 0) return null;

        var npc = _npcManager.Scapegoats[0];
        (_player.transform.position, npc.transform.position) = (npc.transform.position, _player.transform.position);
        npc.ResetMovement();
        if (convert)
        {
            npc.SetScapegoat(false);
        }

        _p2PrimaryLastUseTime = Time.time;
        return npc;
    }

    public float GetP1SecondaryCd()
    {
        return GetSkillRemainingCooldown(_p1SecondaryLastUseTime, _gameSetting.p1SecondaryCd);
    }

    public float GetP2PrimaryCd()
    {
        return GetSkillRemainingCooldown(_p2PrimaryLastUseTime, _gameSetting.p2PrimaryCd);
    }

    protected override void OnDestroy()
    {
        if (_p1SecondaryCoroutine != null)
        {
            StopCoroutine(_p1SecondaryCoroutine);
        }
    }
}