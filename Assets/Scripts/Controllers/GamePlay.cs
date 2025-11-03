using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePlay : MonoBehaviour
{
    public static GamePlay instance;
    [SerializeField]
    private Text scoretext, endscore, bestscore, gameOvertext;
    [SerializeField]
    private Button restartbutton, introductionbutton;
    [SerializeField]
    private GameObject Pausepanel;
    [SerializeField]
    private GameObject[] birds;

    [SerializeField]
    private Sprite[] medals;

    [SerializeField]
    private Image medalimage;

    void Awake()
    {

        MakeInstance();
        
        
        
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void MakeInstance()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    public void PauseGame()
    {
        if (Bird.instance != null)
        {
            if (Bird.instance.isAlive)
            {
                Pausepanel.SetActive(true);
                medalimage.sprite = medals[0];
                gameOvertext.gameObject.SetActive(false);
                endscore.text = "" + Bird.instance.Score;
                bestscore.text = "" + GameController.instance.GetHighScore();
                Time.timeScale = 0f;
                restartbutton.onClick.RemoveAllListeners();
                restartbutton.onClick.AddListener(() => ResumeGame());
            }
        }
    }
    public void GoToMenuBtn()
    {
        //  Application.LoadLevel("Menu");
        SceneFader.instance.FadeIn("Menu");
    }
    public void ResumeGame()
    {
        Pausepanel.SetActive(false);
        Time.timeScale = 1f;
    }
    public void RestartGame()
    {
        SceneFader.instance.FadeIn(Application.loadedLevelName);

    }
    public void PlayGame()
    {
        
        introductionbutton.gameObject.SetActive(false);
        birds[GameController.instance.GetSelectedBird()].SetActive(true);
        Debug.Log(GameController.instance.GetSelectedBird());
        if (GameController.instance.GetSelectedBird() == 1)
        {
            Bird.instance.isAlive = true;
            birds[GameController.instance.GetSelectedBird()].SetActive(true);
            birds[GameController.instance.GetSelectedBird() - 1].SetActive(false);
            birds[GameController.instance.GetSelectedBird() + 1].SetActive(false);
        }
        else if (GameController.instance.GetSelectedBird() == 0)
        {
            Bird.instance.isAlive = true;
            birds[GameController.instance.GetSelectedBird()].SetActive(true);
            birds[GameController.instance.GetSelectedBird() + 2].SetActive(false);
            birds[GameController.instance.GetSelectedBird() + 1].SetActive(false);

        }
        else if (GameController.instance.GetSelectedBird() == 2)
        {
            Bird.instance.isAlive = true;
            birds[GameController.instance.GetSelectedBird()].SetActive(true);
            birds[GameController.instance.GetSelectedBird() - 1].SetActive(false);
            birds[GameController.instance.GetSelectedBird() - 2].SetActive(false);

        }
        scoretext.gameObject.SetActive(true);
        Time.timeScale = 1f;

    }
    public void SetScore(int score)
    {
        scoretext.text = "" + score;

    }
    public void PlayerDiedShowScore(int score)
    {
        Pausepanel.SetActive(true);
        gameOvertext.gameObject.SetActive(true);
        scoretext.gameObject.SetActive(false);

        endscore.text = "" + score;
        if (score > GameController.instance.GetHighScore())
        {
            GameController.instance.SetHighScore(score);
        }
        bestscore.text = "" + GameController.instance.GetHighScore();

        if (score <= 20)
        {
            medalimage.sprite = medals[0];
        }
        else if (score > 20 && score < 40)
        {
            medalimage.sprite = medals[1];
            if (GameController.instance.IsUnlockedGreenBird() == 0)
            {
                GameController.instance.UnlockGreenBird();
            }

        }
        else
        {
            medalimage.sprite = medals[2];
            if (GameController.instance.IsUnlockedGreenBird() == 0)
            {
                GameController.instance.UnlockGreenBird();
            }
            if (GameController.instance.IsUnlockedRedBird() == 0)
            {
                GameController.instance.UnlockRedBird();
            }

        }
        restartbutton.onClick.RemoveAllListeners();
        restartbutton.onClick.AddListener(() => RestartGame());
    }
}
