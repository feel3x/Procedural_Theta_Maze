using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent (typeof(GameLoop))]
public class GameManager : MonoBehaviour
{

    public GameLoop gameLoop;

    public int currentSeed = 1;

    public SceneLoader sceneLoader;

    public float goal = 5;

    public int hardGameplayAt = 100;

    public ThetaMazeMesh currentMaze;
    public GameObject mazePrefab;

    public ThetaMazeCharacterController characterController;

    public Xmanager theX;

    public ThetaMazePathLine mazePathLine;

    public ItemGenerator itemGenerator;
    public static GameManager instance;

    public TextMeshProUGUI goalText;
    public TextMeshProUGUI currentXText;

    public bool gameRunning = false;

    public DifficultyParameter easy = new DifficultyParameter(125, 0.7f, 40, 0.1f, 10);
    public DifficultyParameter hard = new DifficultyParameter(20, 0.2f, 20, 0.8f, 4);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //set difficulties

        sceneLoader.gameObject.SetActive(true);
        if(instance == null)
        {
            instance = this;
        }

        if (GameData.instance != null)
        {
            currentSeed = GameData.instance.level;
        }

        prepareRound();
        StartCoroutine("scaleUpMazeAndStartRound");
        AudioManager.Instance?.PlayMusic("Gameplay");

        
    }

    private void OnEnable()
    {
        gameLoop.loopFinished += loopFinished;
    }
    private void OnDisable()
    {
        gameLoop.loopFinished -= loopFinished;
    }
    public void prepareRound()
    {
        //calculate difficulties
        float diffLerp = currentSeed / hardGameplayAt;
        DifficultyParameter difficulties = new DifficultyParameter(
            Mathf.RoundToInt(Mathf.Lerp(easy.amountWallsRemoved, hard.amountWallsRemoved, diffLerp)),
            Mathf.Lerp(easy.speedOfX, hard.speedOfX, diffLerp),
            Mathf.RoundToInt(Mathf.Lerp(easy.amountNumbersSpawned, hard.amountNumbersSpawned, diffLerp)),
            Mathf.Lerp(easy.chanceToSpawnOnPath, hard.chanceToSpawnOnPath, diffLerp),
            Mathf.Lerp(easy.innerLoopLength, hard.innerLoopLength, diffLerp)
            );


        Random.InitState(currentSeed);
        goal = Random.Range(-9, 10);
        goalText.text = "<color=#00115E>int</color> <color=#14116E>count</color>=<color=#24E0A3>"+(currentSeed-1).ToString()+"</color>;\r\n<color=#3D004D>while</color>(x==<color=green>" + goal.ToString() + "</color>) {";
        goalText.GetComponent<Animation>().Play();


        //create Maze
        GameObject newMazeObj = Instantiate(mazePrefab);
        currentMaze = newMazeObj.GetComponent<ThetaMazeMesh>();
        currentMaze.amountWallsRemoved = difficulties.amountWallsRemoved;
        currentMaze.StartGeneration();

        //gameloop
        gameLoop.timePerLoop = difficulties.innerLoopLength;
        

        //initialize player
        characterController.mazeMesh = currentMaze;
        characterController.initializeCharacterController(new Vector2Int(currentMaze.rings - 1, Random.Range(0, currentMaze.segments - 1)));
        

        //initialize X
        theX.maze = currentMaze;
        theX.initX(new Vector2Int(currentMaze.rings - 1, Random.Range(0, currentMaze.segments - 1)));
        theX.GetComponent<FollowLine>().speed = difficulties.speedOfX;

        //initialize GPS line
        mazePathLine.mazeMesh = currentMaze;
        mazePathLine.startCell = theX.currentCell;
        mazePathLine.initMazePathLine();
        
        //generate Items
        itemGenerator.maze = currentMaze;
        itemGenerator.amountGood = difficulties.amountNumbersSpawned;
        itemGenerator.chanceToSpawnOnPath = difficulties.chanceToSpawnOnPath;
        itemGenerator.generateItems();

    }

    private void loopFinished()
    {
        itemGenerator.generateItems();
    }

    public void startRound()
    {
        gameRunning = true;
        gameLoop.StartGame();
    }

    public void checkNextRound()
    {
        if(!gameRunning)
        {
            return;
        }

        //first stop everything needed
        gameLoop.pauseLoop();
        gameRunning = false;

        //x is in the middle and now we need to check if we can do another round or game over
        if (theX.currentValue == goal)
        {
            //goal reached next loop!
            nextRound();
        }
        else
        {
            gameOver();
        }
    }

    public void gameOver()
    {
        //present end screen
        if (GameData.instance != null)
        {
            GameData.instance.endCount = currentSeed;
        }
        sceneLoader.LoadGamescene(2);


    }

    public void nextRound()
    {
        currentSeed += 1;
        //start scaling the old maze and start new rount
        StartCoroutine("scaleMazeAndPlayer");
    }


    private IEnumerator scaleUpMazeAndStartRound()
    {
        AudioManager.Instance?.PlayOneShot("MazeFlyBy");
        float timeStarted = Time.time;
        float timeAvailable = 1.5f;
        float timeElapsed = 0;
        while (timeElapsed < timeAvailable)
        {
            timeElapsed = Time.time - timeStarted;
            float lerp = timeElapsed / timeAvailable;

            currentMaze.gameObject.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, lerp);
            yield return null;
        }

        yield return new WaitForSeconds(2);
        startRound();
    }

    private IEnumerator scaleMazeAndPlayer()
    {
        float timeStarted = Time.time;
        float timeAvailable = 1.5f;
        float timeElapsed = 0;
        ThetaMazeMesh oldMaze = currentMaze;

        characterController.gameObject.transform.localScale = Vector3.zero;
        theX.gameObject.transform.localScale = Vector3.zero;
        prepareRound();
        StartCoroutine("scaleUpMazeAndStartRound");
        while (timeElapsed < timeAvailable)
        {
            timeElapsed = Time.time - timeStarted;
            float lerp = timeElapsed / timeAvailable;

            oldMaze.gameObject.transform.localScale =Vector3.Lerp(Vector3.one, Vector3.one * 40, lerp);
            //characterController.gameObject.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, lerp);
            //theX.gameObject.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, lerp);
            yield return null;
        }
        theX.gameObject.GetComponent<Animation>().Play();  
        characterController.gameObject.GetComponent<Animation>().Play();    
        Destroy(oldMaze.gameObject);
        //startRound();
    }

    // Update is called once per frame
    void Update()
    {
        currentXText.text = "<color=#14116E>currentX</color>=<color=#24E0A3>" + theX.eatenValue.ToString()+"</color>;";
    }
}

public class DifficultyParameter
    {
    public int amountWallsRemoved = 100;
    public float speedOfX = 0.5f;
    public int amountNumbersSpawned = 30;
    public float chanceToSpawnOnPath = 0.4f;
    public float innerLoopLength = 10f;

    public DifficultyParameter(int amountWallsRemoved, float speedOfX, int amountNumbersSpawned, float chanceToSpawnOnPath, float innerLoopLength)
    {
        this.amountWallsRemoved = amountWallsRemoved;
        this.speedOfX = speedOfX;
        this.amountNumbersSpawned = amountNumbersSpawned;
        this.chanceToSpawnOnPath = chanceToSpawnOnPath;
        this.innerLoopLength = innerLoopLength; 
    }
}
