using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ToturiaUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyMoveUpText;
    [SerializeField] private TextMeshProUGUI keyMoveDownText;
    [SerializeField] private TextMeshProUGUI keyMoveLeftText;
    [SerializeField] private TextMeshProUGUI keyMoveRightText;
    [SerializeField] private TextMeshProUGUI keyInteractText;
    [SerializeField] private TextMeshProUGUI keyInterAltText;
    [SerializeField] private TextMeshProUGUI keyPauseText;
    [SerializeField] private TextMeshProUGUI keyG_InteractText;
    [SerializeField] private TextMeshProUGUI keyG_InterAltText;
    [SerializeField] private TextMeshProUGUI keyG_PauseText;

    private void Start()
    {
        GameInput.Instance.OnBindingRebind += Instance_OnBindingRebind;
        KitchenGameManager.Instance.OnStateChanged += Instance_OnStateChanged;
        updateVisual();
        Show();
    }

    private void Instance_OnStateChanged(object sender, System.EventArgs e)
    {
        if(KitchenGameManager.Instance.IsCountDownToStartActive())
        {
            Hide();
        }
    }

    private void Instance_OnBindingRebind(object sender, System.EventArgs e)
    {
        updateVisual();
    }

    private void updateVisual()
    {
        keyMoveUpText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_up);
        keyMoveDownText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_down);
        keyMoveLeftText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_left);
        keyMoveRightText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_right);
        keyInteractText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Interact);
        keyInterAltText.text = GameInput.Instance.GetBindingText(GameInput.Binding.InteractAlternate);
        keyPauseText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Pause);
        keyG_InteractText.text = GameInput.Instance.GetBindingText(GameInput.Binding.G_Interact);
        keyG_InterAltText.text = GameInput.Instance.GetBindingText(GameInput.Binding.G_InteractAlternate);
        keyG_PauseText.text = GameInput.Instance.GetBindingText(GameInput.Binding.G_Pause);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
