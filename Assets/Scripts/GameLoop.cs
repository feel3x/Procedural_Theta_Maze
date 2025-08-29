using UnityEngine;

public class GameLoop : MonoBehaviour
{

    public float timePerLoop = 30;
    public bool isStarted = false;
    public int loopsDone = 0;

    public float timeLeft = 0;
    public float timeSinceGameStart = 0;
    public float gameStarted = 0;
    private float loopStarted = 0;

    private GameObject progressIndicator;

    public delegate void LoopDelegate();
    public LoopDelegate loopFinished;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartGame();
    }

    public void StartGame()
    {
        loopStarted = Time.time;
        gameStarted = Time.time;    
        isStarted = true;
        timeLeft = 0;
        loopsDone = 0;
        timeSinceGameStart = 0;
        setShader(0);
        AudioManager.Instance?.PlaySFX("Ticking");

    }

    public void pauseLoop()
    {
        isStarted = false;
        setShader(0);
        AudioManager.Instance?.PauseSFX("Ticking");

    }

    public void restartLoop()
    {
        loopFinished?.Invoke();
        loopsDone++;
        loopStarted = Time.time;
        isStarted=true;
        AudioManager.Instance?.PlayOneShot("LoopFinished");

    }

    private void setShader(float normalizedAmount)
    {
        if (progressIndicator == null)
        {
            progressIndicator = GameObject.Find("progressIndicatorMesh");
        }

        if (progressIndicator != null)
        {
            MeshRenderer renderer = progressIndicator.GetComponent<MeshRenderer>();
            renderer.material.SetFloat("_Fill", 1-normalizedAmount);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isStarted)
        {
            timeLeft = timePerLoop - (Time.time - loopStarted);
            timeSinceGameStart = Time.time - gameStarted;

            if (timeLeft <= 0)
                restartLoop();

            setShader((Time.time - loopStarted) / timePerLoop);
        }
    }
}
