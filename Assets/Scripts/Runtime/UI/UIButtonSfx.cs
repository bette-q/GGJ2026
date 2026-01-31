using UnityEngine;
using UnityEngine.UI;

public sealed class UIButtonSfx : MonoBehaviour
{
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        if (_button != null)
        {
            _button.onClick.AddListener(PlayUi);
        }
    }

    private void PlayUi()
    {
        FMODManager.Instance?.PlayUISound();
    }
}
