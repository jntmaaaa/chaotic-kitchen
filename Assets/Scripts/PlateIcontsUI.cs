using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateIcontsUI : MonoBehaviour
{
    [SerializeField] PlateKitchenObject plateKitchenObject;
    [SerializeField] private Transform iconTemplate;
    private void Awake()
    {
        iconTemplate.gameObject.SetActive(false);
    }
    private void Start()
    {
        plateKitchenObject.OnIngredientAdd += PlateKitchenObject_OnIngredientAdd;
    }

    private void PlateKitchenObject_OnIngredientAdd(object sender, PlateKitchenObject.OnIngredientAddEventArgs e)
    {
        UpdateVisual();
    }
    private void UpdateVisual()
    {
        foreach (Transform child in transform)
        {
            if (child == iconTemplate) continue;

            Destroy (child.gameObject);
        }

        foreach(KitchenObjectSo kitchenObjectSo in plateKitchenObject.GetKitchenObjectSoList())
        {
            Transform iconTransform= Instantiate(iconTemplate, transform);
            iconTransform.gameObject.SetActive(true);
            iconTransform.GetComponent<plateIconSingleUI>().SetKitchenObjectSo(kitchenObjectSo);
        }
    }
}
