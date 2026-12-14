using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenObject : MonoBehaviour
{
    [SerializeField] private KitchenObjectSo kitchenObjectSo;

    private IKitchenObjectParent kitchenObjectParent;
    public KitchenObjectSo GetKitchenObjectSo() { return kitchenObjectSo; }

    public void SetKitchenObjectParent(IKitchenObjectParent kitchenObjectParent)
    {
        if(this.kitchenObjectParent!=null)
        {
            this.kitchenObjectParent.clearKitchenObject();
        }


        this.kitchenObjectParent = kitchenObjectParent;
        kitchenObjectParent.SetKitchenObject(this);

        transform.parent=kitchenObjectParent.GetKitchenObjectFollowTransform();
        transform.localPosition= Vector3.zero;
    }
    public IKitchenObjectParent GetKitchenObjectParent() { return kitchenObjectParent; }

    public void DestorySelf()
    {
        kitchenObjectParent.clearKitchenObject();
        Destroy(gameObject);
    }
    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject)
    {
        if(this is PlateKitchenObject)
        {
            plateKitchenObject =this as PlateKitchenObject;
            return true;
        }
        else
        {
            plateKitchenObject=null;
            return false;
        }
    }


    public static KitchenObject spawnKitchenObject(KitchenObjectSo kitchenObjectSo,IKitchenObjectParent kitchenObjectParent)
    {
        Transform kitchenObjectTransform = Instantiate(kitchenObjectSo.prefab);
        KitchenObject kitchenObject= kitchenObjectTransform.GetComponent<KitchenObject>();
        kitchenObject.SetKitchenObjectParent(kitchenObjectParent);


        return kitchenObject;
    }

}
