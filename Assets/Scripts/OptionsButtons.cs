using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsButtons : MonoBehaviour
{
    [SerializeField] private TMP_Text optionsMusicTextTrue;
    [SerializeField] private TMP_Text optionsMusicTextFalse;
    [SerializeField] private TMP_Text optionsSFXTextTrue;
    [SerializeField] private TMP_Text optionsSFXTextFalse;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
        optionsMusicTextTrue.fontStyle = FontStyles.Underline;
        optionsSFXTextTrue.fontStyle = FontStyles.Underline;
    }
    public void MuteMusic()
    {
        AudioManager.Instance.PlayOneShot("Click");
        optionsMusicTextFalse.fontStyle = FontStyles.Underline;
        optionsMusicTextTrue.fontStyle = FontStyles.Normal;
    }
    public void UnMuteMusic()
    {
        AudioManager.Instance.PlayOneShot("Click");
        optionsMusicTextTrue.fontStyle = FontStyles.Underline;
        optionsMusicTextFalse.fontStyle = FontStyles.Normal;
    }

    public void MuteSFX()
    {
        optionsSFXTextFalse.fontStyle = FontStyles.Underline;
        optionsSFXTextTrue.fontStyle = FontStyles.Normal;
    }
    public void UnMuteSFX()
    {
        AudioManager.Instance.PlayOneShot("Click");
        optionsSFXTextTrue.fontStyle = FontStyles.Underline;
        optionsSFXTextFalse.fontStyle = FontStyles.Normal;
    }


}
