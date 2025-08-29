using UnityEngine;

public class MenuManager : MonoBehaviour
{

    public GameObject continueButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.Instance.PlayMusic("MainMenu");

        if(PlayerPrefs.HasKey("highscore"))
        {
            continueButton.SetActive(true);
        }
        else
            { continueButton.SetActive(false); }
    }


    public void MuteMusic()
    {
        AudioManager.Instance?.MuteMusic();
    }

    public void UnMuteMusic()
    {
        AudioManager.Instance?.UnMuteMusic();
    }

    public void MuteSFX()
    {
        AudioManager.Instance?.MuteSFX();
    }

    public void UnMuteSFX()
    {
        AudioManager.Instance?.UnMuteSFX();
    }
}
