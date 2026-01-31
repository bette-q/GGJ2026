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
        var str = "111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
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