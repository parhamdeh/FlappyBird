using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneFader : MonoBehaviour
{
    public static SceneFader instance;

    [SerializeField]
    private GameObject fadeCanvas;

    [SerializeField]
    private Animator animFader;

    void Awake()
    {

        MakeSingleton();


    }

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

    public void FadeIn(string levelname)
    {
        StartCoroutine(FadeInAnimation(levelname));
    }
    public void FadeOut()
    {
        StartCoroutine(FadeOutAnimation());
    }

    IEnumerator FadeInAnimation(string levelname)
    {
        fadeCanvas.SetActive(true);
        animFader.Play("FadeIn");
        yield return new WaitForSeconds(0.7f);
        Application.LoadLevel(levelname);
        FadeOut();
    }
    IEnumerator FadeOutAnimation()
    {
        animFader.Play("FadeOut");
        yield return new WaitForSeconds(1f);
        fadeCanvas.SetActive(false);
    }
}
