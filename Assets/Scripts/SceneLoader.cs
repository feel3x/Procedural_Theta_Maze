using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;



public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;
    public Animator transition;
    public float transitionTime = 1f;
    [SerializeField]
    private int level = 1;


    private void Start()
    {
        if(Instance == null) {Instance = this;}
    }

    public void ContinueGame()
    {
        AudioManager.Instance.PlaySFX("Click");
        AudioManager.Instance.FadeOut("MainMenu");
        if(PlayerPrefs.HasKey("highscore"))
        {
            GameData.instance.level = PlayerPrefs.GetInt("highscore");
        }
        else
        {
            GameData.instance.level = 1;
        }
        LoadGamescene(level);
    }
    public void StartGame()
    {                
        AudioManager.Instance.PlaySFX("Click");
        AudioManager.Instance.FadeOut("MainMenu");
        GameData.instance.level = 1;
        LoadGamescene(level);
    }
    public void LoadGamescene(int level)
    {
        StartCoroutine(LoadLevel(level));
    }

    public void ShowCredits()
    {
        AudioManager.Instance.PlaySFX("Click");
        Canvas creditsCanvas = GameObject.Find("Credits_Canvas").gameObject.GetComponent<Canvas>();
        creditsCanvas.sortingOrder = 1;

        CanvasGroup creditsGroup = creditsCanvas.GetComponent<CanvasGroup>();
        creditsGroup.alpha= 1f;

        Canvas mainCanvas = GameObject.Find("Canvas").gameObject.GetComponent<Canvas>();
        mainCanvas.sortingOrder = 0;        
    }

    public void CloseCredits()
    {
        AudioManager.Instance.PlaySFX("Click");
        Canvas creditsCanvas = GameObject.Find("Credits_Canvas").gameObject.GetComponent<Canvas>();
        creditsCanvas.sortingOrder = 0;

        CanvasGroup creditsGroup = creditsCanvas.GetComponent<CanvasGroup>();
        creditsGroup.alpha = 0f;

        Canvas mainCanvas = GameObject.Find("Canvas").gameObject.GetComponent<Canvas>();
        mainCanvas.sortingOrder = 1;
    }

    public void ShowOptions()
    {
        AudioManager.Instance.PlaySFX("Click");
        Canvas optionsCanvas = GameObject.Find("Options_Canvas").gameObject.GetComponent<Canvas>();
        optionsCanvas.sortingOrder = 1;

        CanvasGroup optionsGroup = optionsCanvas.GetComponent<CanvasGroup>();
        optionsGroup.alpha = 1f;

        Canvas mainCanvas = GameObject.Find("Canvas").gameObject.GetComponent<Canvas>();
        mainCanvas.sortingOrder = 0;

    }

    public void CloseOptions()
    {
        AudioManager.Instance.PlaySFX("Click");
        Canvas optionsCanvas = GameObject.Find("Options_Canvas").gameObject.GetComponent<Canvas>();
        optionsCanvas.sortingOrder = 0;

        CanvasGroup optionsGroup = optionsCanvas.GetComponent<CanvasGroup>();
        optionsGroup.alpha = 0f;

        Canvas mainCanvas = GameObject.Find("Canvas").gameObject.GetComponent<Canvas>();
        mainCanvas.sortingOrder = 1;
    }
    IEnumerator LoadLevel(int levelIndex)
    {
        transition.SetTrigger("Start");
        
        yield return new WaitForSeconds(transitionTime);

        SceneManager.LoadScene(levelIndex);

    }

    public void ToIntro()
    {
        AudioManager.Instance.PlaySFX("Click");
        Canvas introCanvas = GameObject.Find("Intro").gameObject.GetComponent<Canvas>();
        introCanvas.sortingOrder = 1;

        CanvasGroup introGroup = introCanvas.GetComponent<CanvasGroup>();
        introGroup.alpha = 1f;

        Canvas mainCanvas = GameObject.Find("Canvas").gameObject.GetComponent<Canvas>();
        mainCanvas.sortingOrder = 0;
    }
    public void ToMainMenu()
    {
        AudioManager.Instance.PlaySFX("Click");
        AudioManager.Instance.FadeOut("Gameplay");
        LoadGamescene(0);
    }

}
