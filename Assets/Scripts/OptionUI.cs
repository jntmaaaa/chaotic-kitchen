using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionUI : MonoBehaviour
{
    public static OptionUI Instance { get; private set; }
    [SerializeField] private Button SoundsEffectButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button moveUpButton;
    [SerializeField] private Button moveDownButton;
    [SerializeField] private Button moveLeftButton;
    [SerializeField] private Button moveRightButton;
    [SerializeField] private Button InteractButton;
    [SerializeField] private Button InteractAlternetButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button G_InteractButton;
    [SerializeField] private Button G_InteractAlternetButton;
    [SerializeField] private Button G_pauseButton;

    [SerializeField] private TextMeshProUGUI soundEffectText;
    [SerializeField] private TextMeshProUGUI musicText;
    [SerializeField] private TextMeshProUGUI moveUpText;
    [SerializeField] private TextMeshProUGUI moveDownText;
    [SerializeField] private TextMeshProUGUI moveLeftText;
    [SerializeField] private TextMeshProUGUI moveRightText;
    [SerializeField] private TextMeshProUGUI InteractText;
    [SerializeField] private TextMeshProUGUI InteractAlternetText;
    [SerializeField] private TextMeshProUGUI pauseText;
    [SerializeField] private TextMeshProUGUI G_InteractText;
    [SerializeField] private TextMeshProUGUI G_InteractAlternetText;
    [SerializeField] private TextMeshProUGUI G_pauseText;

    [SerializeField] private Transform pressToRebindKeyTransform;

    private Action OnCloseButtonAction;
    private void Awake()
    {
        Instance = this;
        SoundsEffectButton.onClick.AddListener(() => { SoundManager.Instance.ChangeVolume(); UpdateVisual(); });
        musicButton.onClick.AddListener(() => { MusicManager.Instance.ChangeVolume();UpdateVisual(); });
        closeButton.onClick.AddListener(() => { hide();OnCloseButtonAction(); });

        moveUpButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.Move_up); });
        moveDownButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.Move_down); });
        moveLeftButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.Move_left); });
        moveRightButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.Move_right); });
        InteractButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.Interact); });
        InteractAlternetButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.InteractAlternate); });
        pauseButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.Pause); });
        G_InteractButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.G_Interact); });
        G_InteractAlternetButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.G_InteractAlternate); });
        G_pauseButton.onClick.AddListener(() => { RebindBinding(GameInput.Binding.G_Pause); });
    }
    private void Start()
    {
        KitchenGameManager.Instance.OnGameUnpaused += Instance_OnGameUnpaused;
        UpdateVisual();
        hide();
        hidePressToRebindKey();
    }

    private void Instance_OnGameUnpaused(object sender, System.EventArgs e)
    {
        hide();
    }

    private void UpdateVisual()
    {
        soundEffectText.text = "Sound Effects:" + Mathf.Round(SoundManager.Instance.GetVolume() * 10f);
        musicText.text = "Music:" + Mathf.Round(MusicManager.Instance.GetVolume() * 10f);


        moveUpText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_up);
        moveDownText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_down);
        moveLeftText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_left);
        moveRightText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_right);
        InteractText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Interact);
        InteractAlternetText.text = GameInput.Instance.GetBindingText(GameInput.Binding.InteractAlternate);
        pauseText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Pause);
        G_InteractText.text = GameInput.Instance.GetBindingText(GameInput.Binding.G_Interact);
        G_InteractAlternetText.text = GameInput.Instance.GetBindingText(GameInput.Binding.G_InteractAlternate);
        G_pauseText.text = GameInput.Instance.GetBindingText(GameInput.Binding.G_Pause);

    }
    public void show(Action OnCloseButtonAction)
    {
        this.OnCloseButtonAction = OnCloseButtonAction;
        gameObject.SetActive(true );
        closeButton.Select();
    }
    public void hide()
    {
        gameObject.SetActive(false );
    }
    private void showPressToRebindKey()
    {
        pressToRebindKeyTransform.gameObject.SetActive(true );
    }
    private void hidePressToRebindKey()
    {
        pressToRebindKeyTransform.gameObject.SetActive(false );
    }
    private void RebindBinding(GameInput.Binding binding)
    {
        showPressToRebindKey();
        GameInput.Instance.RebindBinding(binding,()=> { hidePressToRebindKey();UpdateVisual(); });

    }
}
