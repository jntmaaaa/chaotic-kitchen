using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private BaseCounter baseCounter;
    [SerializeField] private GameObject[] visualGameobjectArray;
    // Start is called before the first frame update
    void Start()
    {
        Player.Instance.OnSelectedcounterChanged += Player_OnSelectedcounterChanged;
    }

    private void Player_OnSelectedcounterChanged(object sender, Player.OnSelectedCounterChangedEventArgs e)
    {
        if(e.selectedCounter==baseCounter)
        {
            show();
        }
        else
        {
            hide();
        }
    }

    private void show()
    {
        foreach(GameObject gameObject in visualGameobjectArray)
        { gameObject.SetActive(true); }

    }


    private void hide()
    {
        foreach (GameObject gameObject in visualGameobjectArray) { gameObject.SetActive(false); }

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
