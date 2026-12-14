using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DelieverResultUI : MonoBehaviour
{
    private const string POP_UP = "Popup";

    [SerializeField] private Image backGroundImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Color successColor;
    [SerializeField] private Color failedColor;
    [SerializeField] private Sprite SuccessSprite;
    [SerializeField] private Sprite FailedSprite;

    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        DelieveryManager.instance.OnRecipeSuccess += Instance_OnRecipeSuccess;
        DelieveryManager.instance.OnRecipeFailed += Instance_OnRecipeFailed;
        gameObject.SetActive(false);
    }

    private void Instance_OnRecipeFailed(object sender, System.EventArgs e)
    {
        gameObject.SetActive(true);
        animator.SetTrigger(POP_UP);
        backGroundImage.color = failedColor; 
        iconImage.sprite= FailedSprite;
        messageText.text = "Delievery\nFailed";
    }

    private void Instance_OnRecipeSuccess(object sender, System.EventArgs e)
    {
        gameObject.SetActive(true);
        animator.SetTrigger(POP_UP);
        backGroundImage.color = successColor;
        iconImage.sprite = SuccessSprite;
        messageText.text = "Delievery\nSuccess";
    }
}
