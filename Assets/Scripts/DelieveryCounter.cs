using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelieveryCounter : BaseCounter
{
    public static DelieveryCounter instance { get; private set; }
    private void Awake()
    {
        instance = this; 
    }
    public override void Interact(Player player)
    {
       if(player.HasKitchenObject())
        {
            if(player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
            {
                DelieveryManager.instance.DelieverRecipe(plateKitchenObject);

                player.GetKitchenObject().DestorySelf();
            }
        }
    }
}
