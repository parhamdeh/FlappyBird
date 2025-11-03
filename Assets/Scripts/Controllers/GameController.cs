using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;

    private const string HIGH_SCORE = "High Score";
    private const string SELECTED_BIRD = "Selected Bird";
    private const string GREEN_BIRD = "Green Bird";
    private const string RED_BIRD = "Red Bird";

    void Awake()
    {
        MakeSingleton();
        IsTheGameStarted();
    }
    void Start()
    {

    }

    // Update is called once per frame
    void MakeSingleton()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    void IsTheGameStarted()
    {
        if (!PlayerPrefs.HasKey("IsTheGameStarted"))
        {
            
            PlayerPrefs.SetInt(HIGH_SCORE, 0);
            PlayerPrefs.SetInt(SELECTED_BIRD, 0);
            PlayerPrefs.SetInt(GREEN_BIRD, 0);
            
            PlayerPrefs.SetInt(RED_BIRD, 0);
            
            PlayerPrefs.SetInt("IsTheGameStarted", 0);
        }

    }

    public void SetHighScore(int score)
    {
        PlayerPrefs.SetInt(HIGH_SCORE, score);
    }
    public int GetHighScore()
    {
        return PlayerPrefs.GetInt(HIGH_SCORE);
    }

    // 
    public void SetSelectedBird(int Selected)
    {
        PlayerPrefs.SetInt(SELECTED_BIRD, Selected);
        PlayerPrefs.Save();
    }
    public int GetSelectedBird()
    {
        return PlayerPrefs.GetInt(SELECTED_BIRD);
    }

    // 
    public void UnlockGreenBird()
    {
        PlayerPrefs.SetInt(GREEN_BIRD, 1);
    }
    public int IsUnlockedGreenBird()
    {
        return PlayerPrefs.GetInt(GREEN_BIRD);
    }
    // 
    public void UnlockRedBird()
    {
        PlayerPrefs.SetInt(RED_BIRD, 1);
    }
    public int IsUnlockedRedBird()
    {
        return PlayerPrefs.GetInt(RED_BIRD);
    }
}
