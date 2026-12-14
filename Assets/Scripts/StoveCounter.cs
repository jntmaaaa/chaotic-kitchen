using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CuttingCounter;

public class StoveCounter : BaseCounter,IHasProgress
{
    private float fryingTimer;
    [SerializeField] private FryingRecipeSo[] fryingRecipeSoArray;
    [SerializeField] private BurningRecipeSo[] burningRecipeSoArray;
    private FryingRecipeSo fryingRecipeSo;
    private State state;
    private float burningTimer;
    private BurningRecipeSo burningRecipeSo;


    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;

    public class OnStateChangedEventArgs : EventArgs
    {
        public State state;
    }
    public enum State
    {
        Idle,
        Frying,
        Fried,
        Burned,
    }

    private void Start()
    {
        state = State.Idle;
    }
    private void Update()
    {
        switch (state)
        {
            case State.Idle:
                break; 
            case State.Frying:
                if (HasKitchenObject())
                {
                    fryingTimer += Time.deltaTime;
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = fryingTimer / fryingRecipeSo.fryingTimerMax });
                    if (fryingTimer > fryingRecipeSo.fryingTimerMax)
                    {

                        GetKitchenObject().DestorySelf();
                        KitchenObject.spawnKitchenObject(fryingRecipeSo.output, this);
                        state = State.Fried;
                        burningTimer = 0;
                        burningRecipeSo=GetBurningRecipeSoInputWith(GetKitchenObject().GetKitchenObjectSo());

                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = state });
                        

                    }
                }
                break;
            case State.Fried:
                if (HasKitchenObject())
                {
                    burningTimer += Time.deltaTime;
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = burningTimer/burningRecipeSo.burningTimerMax });
                    if (burningTimer > burningRecipeSo.burningTimerMax)
                    {

                        GetKitchenObject().DestorySelf();
                        KitchenObject.spawnKitchenObject(burningRecipeSo.output, this);
                        state = State.Burned;
                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = state });
                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized =0f });

                    }
                }
                break;
            case State.Burned:
                break;

        }
       
        

    }


    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        {
            if (player.HasKitchenObject())
            {
                if (HasRecipeWithInput(player.GetKitchenObject().GetKitchenObjectSo()))
                {
                    player.GetKitchenObject().SetKitchenObjectParent(this);
                    fryingRecipeSo=GetFryingRecipeSoInputWith(GetKitchenObject().GetKitchenObjectSo());
                    state = State.Frying;
                    fryingTimer = 0;
                    OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = state });
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = fryingTimer / fryingRecipeSo.fryingTimerMax });
                }


            }
        }
        else
        {
            if (player.HasKitchenObject())
            {
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {

                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSo()))
                    {
                        GetKitchenObject().DestorySelf();


                        state = State.Idle;
                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = state });
                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = 0f });
                    }

                }
               
            }
            else
            {
                GetKitchenObject().SetKitchenObjectParent(player);
                state = State.Idle;
                OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = state });
                OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = 0f });
            }
        }
    }


    private KitchenObjectSo GetOutputForInput(KitchenObjectSo inputKitchenObjectSo)
    {
        FryingRecipeSo fryingRecipeSO = GetFryingRecipeSoInputWith(inputKitchenObjectSo);
        if (fryingRecipeSO != null)
        {
            return fryingRecipeSO.output;
        }
        else
        {
            return null;
        }


    }
    private bool HasRecipeWithInput(KitchenObjectSo inputKitchenObjectSo)
    {
        FryingRecipeSo fryingRecipeSo = GetFryingRecipeSoInputWith(inputKitchenObjectSo);
        return fryingRecipeSo != null;

    }



    private FryingRecipeSo GetFryingRecipeSoInputWith(KitchenObjectSo inputKitchenObjectSo)
    {
        foreach (FryingRecipeSo fryingRecipeSo in fryingRecipeSoArray)
        {
            if (fryingRecipeSo.input == inputKitchenObjectSo)

            {
                return fryingRecipeSo;
            }
        }
        return null;
    }

    private BurningRecipeSo GetBurningRecipeSoInputWith(KitchenObjectSo inputKitchenObjectSo)
    {
        foreach (BurningRecipeSo burningRecipeSo in burningRecipeSoArray)
        {
            if (burningRecipeSo.input == inputKitchenObjectSo)

            {
                return burningRecipeSo;
            }
        }
        return null;
    }
    public bool isFried()
    {
        return state==State.Fried;
    }


}
