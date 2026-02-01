using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoryView : BaseMono
{
    private TMP_Text _content;
    private TMPTypeWriter _typeWriter;

    protected override void InitComponent()
    {
        gameObject.GetChildComponent<Button>("Bg").onClick.AddListener(OnClick);
        _content = gameObject.GetChildComponent<TMP_Text>("Content");
        _typeWriter = new TMPTypeWriter(_content,0.02f);
    }

    public void Play()
    {
        var str = "在一场诡异的假面舞会中，每个人都戴着相同的面具。众人之中，有人并非人类。一方隐藏自己，另一方在节奏中寻找破绽。在舞曲结束之前，伪装成功，或被当场识破?";
        _typeWriter.StartTyping(str);
        _gameManager.ChangeState(GameState.BeforeGameStart);
    }

    private void OnClick()
    {
        if (_typeWriter.IsTyping())
        {
            _typeWriter.Skip();
            return;
        }
        _gameManager.UIRoot.OpenView<TutorialView>();
        _npcManager.Spawn();
    }
}