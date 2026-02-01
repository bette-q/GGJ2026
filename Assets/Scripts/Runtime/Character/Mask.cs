using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mask : BaseMono
{
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    private Animation _anim;
    private Animation _maskAnim;
    private MeshRenderer _left;
    private MeshRenderer _right;

    private MeshRenderer _maskRenderer1;
    private MeshRenderer _maskRenderer2;
    private MeshRenderer _maskRenderer3;

    private GameObject _catch;

    private NPC _npc;
    private Player _player;
    private PlayerMaskType _curMaskType;

    private Coroutine _catchCoroutine;

    public PlayerMaskType CurMaskType => _curMaskType;

    protected override void InitComponent()
    {
        _anim = gameObject.GetChildComponent<Animation>("Move");
        _left = gameObject.GetChildComponent<MeshRenderer>("Move/人物左向");
        _right = gameObject.GetChildComponent<MeshRenderer>("Move/人物右向");

        _maskAnim = gameObject.GetChildComponent<Animation>("Mask");
        _maskRenderer1 = gameObject.GetChildComponent<MeshRenderer>("Mask/人物1");
        _maskRenderer2 = gameObject.GetChildComponent<MeshRenderer>("Mask/人物2");
        _maskRenderer3 = gameObject.GetChildComponent<MeshRenderer>("Mask/人物3");

        _catch = gameObject.GetChildGameObject("Catch");

        _npc = gameObject.GetComponent<NPC>();
        _player = gameObject.GetComponent<Player>();
        SetMask(PlayerMaskType.Mask1);

        _maskAnim.gameObject.SetActive(false);
        _anim.gameObject.SetActive(true);
        _catch.SetActive(false);
    }


    protected override void InitEvent()
    {
        AddEvent(EventKey.PlayerSwitchMask1, OnPlayerSwitchMask1);
        AddEvent(EventKey.PlayerSwitchMask2, OnPlayerSwitchMask2);
    }

    private void OnPlayerSwitchMask1(object obj)
    {
        if (_player?.IsPlayer1 == true)
        {
            SetMask((PlayerMaskType)obj);
        }
    }

    private void OnPlayerSwitchMask2(object obj)
    {
        if (_npc?.IsScapegoat == true || _player?.IsPlayer1 == false)
        {
            SetMask((PlayerMaskType)obj);
        }
    }


    public void ApplyMask(PlayerMaskType type)
    {
        SetMask(type);
    }

    private void SetImage(MeshRenderer meshRenderer, PlayerMaskType maskType, bool isLeft)
    {
        var mpb = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(mpb);
        var newTexture = Resources.Load<Texture2D>(maskType.GetMaskName(isLeft));
        mpb.SetTexture(MainTex, newTexture);
        meshRenderer.SetPropertyBlock(mpb);
    }

    private void SetMask(PlayerMaskType type)
    {
        var oldType = _curMaskType;
        _curMaskType = type;
        SetMaskImg(oldType);
        SetMoveImg();
    }

    private string GetMaskAnimName(PlayerMaskType oldType)
    {
        if (oldType == PlayerMaskType.Mask1 && _curMaskType == PlayerMaskType.Mask2)
        {
            return "1换2";
        }

        if (oldType == PlayerMaskType.Mask2 && _curMaskType == PlayerMaskType.Mask1)
        {
            return "2换1";
        }

        if (oldType == PlayerMaskType.Mask1 && _curMaskType == PlayerMaskType.Mask3)
        {
            return "1换3";
        }

        if (oldType == PlayerMaskType.Mask3 && _curMaskType == PlayerMaskType.Mask1)
        {
            return "3换1";
        }

        if (oldType == PlayerMaskType.Mask2 && _curMaskType == PlayerMaskType.Mask3)
        {
            return "2换3";
        }

        if (oldType == PlayerMaskType.Mask3 && _curMaskType == PlayerMaskType.Mask2)
        {
            return "3换2";
        }

        return null;
    }

    private bool IsLeft()
    {
        return _player?.IsLeft ?? _npc.IsLeft;
    }

    private void SetMaskImg(PlayerMaskType oldType)
    {
        var isLeft = IsLeft();
        SetImage(_maskRenderer1, PlayerMaskType.Mask1, isLeft);
        SetImage(_maskRenderer2, PlayerMaskType.Mask2, isLeft);
        SetImage(_maskRenderer3, PlayerMaskType.Mask3, isLeft);

        if (oldType != _curMaskType)
        {
            _anim.gameObject.SetActive(false);
            _maskAnim.gameObject.SetActive(true);
            var animName = GetMaskAnimName(oldType);
            _maskAnim.Play(animName);
            FinishMaskAnim(animName);
            // StartCoroutine(WaitForMaskAnimComplete(animName));
            //Debug.Log($"播放了动画  {animName}");
        }
    }

    // private IEnumerator WaitForMaskAnimComplete(string animName)
    // {
    //     var clip = _maskAnim.GetClip(animName);
    //     if (clip != null)
    //     {
    //         yield return new WaitForSeconds(clip.length);
    //     }
    //
    //     _maskAnim.gameObject.SetActive(false);
    //     _anim.gameObject.SetActive(true);
    //     var isLeft = IsLeft();
    //     _left.gameObject.SetActive(isLeft);
    //     _right.gameObject.SetActive(!isLeft);
    // }

    private void SetMoveImg()
    {
        SetImage(_left, _curMaskType, true);
        SetImage(_right, _curMaskType, false);
    }

    // public float SetDirection(bool isToLeft)
    // {
    //     SetMaskImg(_curMaskType);
    //     _left.gameObject.SetActive(true);
    //     _right.gameObject.SetActive(true);
    //     var anim = isToLeft ? "MoveLeft" : "MoveRight";
    //     _anim.Play(anim);
    //     return _anim.GetClip(anim).length;
    // }

    public float SetDirection(bool isToLeft)
    {
        SetMaskImg(_curMaskType);

        _left.gameObject.SetActive(true);
        _right.gameObject.SetActive(true);

        var animName = isToLeft ? "MoveLeft" : "MoveRight";
        var state = _anim[animName];
        state.enabled = true;
        state.time = state.length;
        _anim.Play(animName);
        _anim.Sample();
        _anim.Stop();

        return 0;
    }

    public void Reset()
    {
        var isLeft = IsLeft();
        _left.gameObject.SetActive(isLeft);
        _right.gameObject.SetActive(!isLeft);
    }

    private void FinishMaskAnim(string animName)
    {
        var state = _maskAnim[animName];
        if (state == null) return;

        state.enabled = true;
        state.time = state.length;
        _maskAnim.Play(animName);
        _maskAnim.Sample();
        _maskAnim.Stop();

        _maskAnim.gameObject.SetActive(false);
        _anim.gameObject.SetActive(true);

        var isLeft = IsLeft();
        _left.gameObject.SetActive(isLeft);
        _right.gameObject.SetActive(!isLeft);
    }


    public void BeCaught()
    {
        if (_catchCoroutine != null)
        {
            StopCoroutine(_catchCoroutine);
            _catchCoroutine = null;
        }

        MoveRole(false);
        _catch.SetActive(true);
        _npc?.StopMoveByCatch();
        _catchCoroutine = StartCoroutine(CatchRoutine());
    }

    private IEnumerator CatchRoutine()
    {
        yield return new WaitForSeconds(_gameSetting.catchWaitTime);
        ReleaseCatch();
    }

    public void MoveRole(bool isReset)
    {
        var pos = isReset ? Vector3.zero : new Vector3(99999, 99999, 99999);
        _anim.transform.localPosition = pos;
        _maskAnim.transform.localPosition = pos;
    }

    private void ReleaseCatch()
    {
        _catch.SetActive(false);
        MoveRole(true);
        _npc?.ResumeMove();
        _catchCoroutine = null;
    }

    protected override void OnDestroy()
    {
        if (_catchCoroutine != null)
        {
            StopCoroutine(_catchCoroutine);
        }

        base.OnDestroy();
    }
}