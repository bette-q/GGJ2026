using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance => _instance ??= GameObject.Find("GameManager").GetComponent<GameManager>();
    public UIRoot UIRoot => _uiRoot ??= GameObject.Find("UIRoot").GetComponent<UIRoot>();

    private UIRoot _uiRoot;
    private static GameManager _instance;

    public int CurrentNpcMaskIndex { get; private set; } = -1;

    public void SetCurrentNpcMaskIndex(int maskIndex)
    {
        CurrentNpcMaskIndex = maskIndex;
    }
}
