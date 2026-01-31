using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mask : BaseMono
{
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    private Animation _anim;
    private MeshRenderer _left;
    private MeshRenderer _right;

    private NPC _npc;
    private Player _player;
    private PlayerMaskType _curMaskType;

    public PlayerMaskType CurMaskType => _curMaskType;

    protected override void InitComponent()
    {
        _anim = gameObject.GetChildComponent<Animation>("Move");
        _left = gameObject.GetChildComponent<MeshRenderer>("Move/人物左向");
        _right = gameObject.GetChildComponent<MeshRenderer>("Move/人物右向");
        _npc = gameObject.GetComponent<NPC>();
        _player = gameObject.GetComponent<Player>();
        SetMask(PlayerMaskType.Mask1);
    }

    protected override void InitEvent()
    {
        if (_npc != null)
        {
            AddEvent(EventKey.NpcSwitchMask, OnSwitchMask);
        }

        AddEvent(EventKey.PlayerSwitchMask, OnPlayerSwitchMask);
    }
    
    private void OnPlayerSwitchMask(object obj)
    {
        if (_npc?.IsScapegoat == true || _player is null)
        {
            SetMask((PlayerMaskType)obj);
        }
    }

    private void OnSwitchMask(object obj)
    {
        if (_npc.IsScapegoat) return;
        SetMask((PlayerMaskType)obj);
    }

    void SetImage(MeshRenderer meshRenderer, bool isLeft)
    {
        var mpb = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(mpb);
        var str = _curMaskType.GetMaskName(isLeft);
        var newTexture = Resources.Load<Texture2D>(_curMaskType.GetMaskName(isLeft));
        mpb.SetTexture(MainTex, newTexture);
        meshRenderer.SetPropertyBlock(mpb);
    }

    private void SetMask(PlayerMaskType type)
    {
        _curMaskType = type;
        SetImage(_left, true);
        SetImage(_right, false);
    }

    public float SetDirection(bool isToLeft)
    {
        var anim = isToLeft ? "MoveLeft" : "MoveRight";
        _anim.Play(anim);
        return _anim.GetClip(anim).length;
    }
}