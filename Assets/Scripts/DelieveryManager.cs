using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelieveryManager : MonoBehaviour
{

    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSuccess;
    public event EventHandler OnRecipeFailed;
    public static DelieveryManager instance { get; private set; }
    [SerializeField] private RecipeListSo recipeListSo;
    private List<RecipeSo> waitingRecipeSoList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private int waitingRecipeMax = 4;
    private int SuccessfulAmount=0;

    private void Awake()
    {
        instance = this;
        waitingRecipeSoList= new List<RecipeSo>();

    }
    private void Update()
    {
        spawnRecipeTimer-=Time.deltaTime;
        if(spawnRecipeTimer <= 0)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;

            if (KitchenGameManager.Instance.IsGamePlaying()&& waitingRecipeSoList.Count < waitingRecipeMax)
            {
                RecipeSo waitingRecipeSo = recipeListSo.recipeSoList[UnityEngine.Random.Range(0, recipeListSo.recipeSoList.Count)];
               
                waitingRecipeSoList.Add(waitingRecipeSo);

                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }

            
        }
    }

    public void DelieverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for(int i=0;i<waitingRecipeSoList.Count;i++)
        {
            RecipeSo waitingRecipeSo= waitingRecipeSoList[i];
            if(waitingRecipeSo.kitchenObjectSoList.Count==plateKitchenObject.GetKitchenObjectSoList().Count)
            {
                bool platesContentMachesRecip = true;
                foreach(KitchenObjectSo recipeKitchenObjectSo in waitingRecipeSo.kitchenObjectSoList)
                {
                    bool ingredientFound= false;
                    foreach(KitchenObjectSo plateKitchenObjectSo in plateKitchenObject.GetKitchenObjectSoList())
                    {
                        if(plateKitchenObjectSo==recipeKitchenObjectSo)
                        {
                            ingredientFound= true;
                            break;
                        }
                    }
                    if(!ingredientFound)
                    {
                        platesContentMachesRecip= false;
                    }

                }

                if (platesContentMachesRecip)
                {
                    SuccessfulAmount++;
                    waitingRecipeSoList.RemoveAt(i);
                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                    OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
                    return;
                }
            }
        }
        OnRecipeFailed?.Invoke(this, EventArgs.Empty);
    }

    public List<RecipeSo>GetWaitingRecipeSoList()
    {
        return waitingRecipeSoList;
    }
    public int GetSuccessfulRecipesAmount()
    {
        return SuccessfulAmount;
    }
}
