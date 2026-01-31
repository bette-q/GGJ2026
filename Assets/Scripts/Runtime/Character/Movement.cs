using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : BaseMono
{
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    private Animation _anim;
    private MeshRenderer _left;
    private MeshRenderer _right;

    protected override void InitComponent()
    {
        base.InitComponent();
        _left = gameObject.GetChildComponent<MeshRenderer>("Move/人物左向");
        _right =  gameObject.GetChildComponent<MeshRenderer>("Move/人物右向");
        SetMoveImg();
    }

    private void SetMoveImg()
    {
        // 方法2：通过MaterialPropertyBlock（性能更好，不创建新材质实例）
        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        _left.GetPropertyBlock(mpb);
        
        Texture2D newTexture = Resources.Load<Texture2D>("Mask2_Left");
        mpb.SetTexture(MainTex, newTexture);
        _left.SetPropertyBlock(mpb);
    }
}
