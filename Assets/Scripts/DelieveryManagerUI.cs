using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelieveryManagerUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private Transform recipeTemplate;
    private void Awake()
    {
        recipeTemplate.gameObject.SetActive(false);

    }
    private void Start()
    {
        DelieveryManager.instance.OnRecipeSpawned += DelieveryManager_OnRecipeSpawned;
        DelieveryManager.instance.OnRecipeCompleted += DelieveryManager_OnRecipeCompleted;
        updateVisual();
    }

    private void DelieveryManager_OnRecipeCompleted(object sender, System.EventArgs e)
    {
        updateVisual();
    }

    private void DelieveryManager_OnRecipeSpawned(object sender, System.EventArgs e)
    {
        updateVisual();
    }

    private void updateVisual()
    {
        foreach(Transform child in container)
        {
            if(child == recipeTemplate ) 
            { 
                continue; 
            }
            Destroy(child.gameObject);
        }

        foreach(RecipeSo recipeSo in DelieveryManager.instance.GetWaitingRecipeSoList())
        {
            Transform recipeTransform = Instantiate(recipeTemplate, container);
            recipeTransform.gameObject.SetActive(true);
            recipeTransform.GetComponent<DelieveryManagerSingleUI>().SetRecipeSo(recipeSo);
        }

    }
}
