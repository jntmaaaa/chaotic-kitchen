using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlateComplateVisual : MonoBehaviour
{
    [Serializable]
    public struct KitchenObjectSo_GameObject
    {
        public KitchenObjectSo kitchenObjectSo;
        public GameObject gameObject;
    }

    [SerializeField] PlateKitchenObject plateKitchenObject;
    [SerializeField] private List<KitchenObjectSo_GameObject> kitchenObjectSoGameObjectList;
    private void Start()
    {
        plateKitchenObject.OnIngredientAdd += PlateKitchenObject_OnIngredientAdd;
        foreach (KitchenObjectSo_GameObject kitchenObjectSoGameObject in kitchenObjectSoGameObjectList)
        {
            kitchenObjectSoGameObject.gameObject.SetActive(false);
        }
    }

    private void PlateKitchenObject_OnIngredientAdd(object sender, PlateKitchenObject.OnIngredientAddEventArgs e)
    {
        foreach(KitchenObjectSo_GameObject kitchenObjectSoGameObject in kitchenObjectSoGameObjectList)
        {
            if (kitchenObjectSoGameObject.kitchenObjectSo == e.kitchenObjectSo)
            {
                kitchenObjectSoGameObject.gameObject.SetActive(true);

            }
        }
    }
}
