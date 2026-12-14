using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObject
{
    public class OnIngredientAddEventArgs : EventArgs
    {
        public KitchenObjectSo kitchenObjectSo;
    }
    public event EventHandler <OnIngredientAddEventArgs> OnIngredientAdd;

    [SerializeField] private List<KitchenObjectSo> validKitchenObjectSoList;
    private List<KitchenObjectSo> kitchenObjectSoList;
    private void Awake()
    {
        kitchenObjectSoList= new List<KitchenObjectSo>();
    }

    public bool TryAddIngredient(KitchenObjectSo kitchenObjectSo)
    {
        if(!validKitchenObjectSoList.Contains(kitchenObjectSo))
        {
            return false;
        }
        if(kitchenObjectSoList.Contains(kitchenObjectSo))
        {
            return false;
        }
        else
        {
            kitchenObjectSoList.Add(kitchenObjectSo);
            OnIngredientAdd?.Invoke(this,new OnIngredientAddEventArgs { kitchenObjectSo=kitchenObjectSo});

            return true;
        }
    }
    public List<KitchenObjectSo>GetKitchenObjectSoList()
    {
        return kitchenObjectSoList;
    }

}
