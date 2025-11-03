using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public static Menu instance;

    [SerializeField]
    private GameObject[] birds;

    private bool isGreenBirdUnlocked, isRedBirdUnlocked;
    void Awake()
    {
        MakeInstance();
    }
    void Start()
    {
        
        
        // PlayerPrefs.DeleteAll();
        // PlayerPrefs.Save();
        CheckIfBirdAreUnlocked();
        birds[GameController.instance.GetSelectedBird()].SetActive(true);
    }

    void MakeInstance()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void CheckIfBirdAreUnlocked()
    {
        
        if (GameController.instance.IsUnlockedGreenBird() == 1)
        {
            // Debug.Log("hi");
            isGreenBirdUnlocked = true;
        }
        if (GameController.instance.IsUnlockedRedBird() == 1)
        {
            
            isRedBirdUnlocked = true;
        }
    }

    public void PlayGame()
    {
        SceneFader.instance.FadeIn("SampleScene");
    }

    public void ChangeBird()
    {


        if (GameController.instance.GetSelectedBird() == 0)
        {
            // 

            if (isGreenBirdUnlocked)
            {

                birds[0].SetActive(false);
                GameController.instance.SetSelectedBird(1);
                birds[GameController.instance.GetSelectedBird()].SetActive(true);
            }
            // 

        }
        else if (GameController.instance.GetSelectedBird() == 1)
        {

            if (isRedBirdUnlocked)
            {
                birds[1].SetActive(false);
                GameController.instance.SetSelectedBird(2);
                birds[GameController.instance.GetSelectedBird()].SetActive(true);
            }
            else
            {
                birds[1].SetActive(false);
                GameController.instance.SetSelectedBird(0);
                birds[GameController.instance.GetSelectedBird()].SetActive(true);

            }
        }
        else if (GameController.instance.GetSelectedBird() == 2)
        {
            birds[2].SetActive(false);
            GameController.instance.SetSelectedBird(0);
            birds[GameController.instance.GetSelectedBird()].SetActive(true);

        }
        Debug.Log(GameController.instance.GetSelectedBird());
    }

    
}
