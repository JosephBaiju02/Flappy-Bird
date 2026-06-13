using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    int playerScore = 0;

    [SerializeField]
    int bestScore = 0;

    [SerializeField]
    TextMeshProUGUI scoreText;

    [Header("Game Over UI Properties")]
    [SerializeField]
    GameObject gameOverUI;
    [SerializeField]
    TextMeshProUGUI bestScoreText;
    [SerializeField]
    TextMeshProUGUI currentScoreText;
    
    [SerializeField]
    GameObject tutorialUI;


    public Player birdScript;
    public PipeSpawner pipeSpawner;

    private bool isTapped = false;

    bool isGameOver = false;
    public bool IsPaused { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool TappedStatus
    {
        get { return isTapped; }
        set { isTapped = value; }
    }

    public static GameManager instance = null;

    [ContextMenu("Reset best Score")]
    public void ResetPlayerData()
    {
        PlayerPrefs.DeleteKey("BestScore");
    }


    public int Score
    {
        get { return playerScore; }
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject); 
            return;
        }
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
    }

    private void Start()
    {
        playerScore = 0;
        scoreText.text = playerScore.ToString();
        tutorialUI.SetActive(true);

      
    }

    
    [ContextMenu("Increase Score")]
    public void AddScore(int score)
    {
        if (!isGameOver)
        {
            playerScore += score;
            scoreText.text = playerScore.ToString();
        }
            
        
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    public void GameOver()
    {
        isGameOver = true;
        CheckBestScore(playerScore);
        gameOverUI.SetActive(true);
        if (currentScoreText)
            currentScoreText.text = playerScore.ToString();

        if (bestScoreText)
            bestScoreText.text = bestScore.ToString();

            }

    public void PauseGame(bool status)
    {
        if (status)
        {
            IsPaused = true;
            if (birdScript)
                birdScript.Pause = true;
            if (pipeSpawner)
                pipeSpawner.Pause = true;
        }
        else
        {
            IsPaused = false;
            if (birdScript)
                birdScript.Pause = false;
            if (pipeSpawner)
                pipeSpawner.Pause = false;
        }
    }


    public void OnFirstTap()
    {

        tutorialUI.SetActive(false);
        birdScript.gameObject.transform.position = new Vector3(0,transform.position.y,transform.position.z);
        pipeSpawner.spawnPipe();
    }

    public void CheckBestScore(int currentScore)
    {
        
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }
        
    }
}
