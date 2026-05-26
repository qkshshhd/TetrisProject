using Global;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum GameState
{
    Ready,   
    Playing,  
    GameOver  
}
public class GameManager : Singleton<GameManager>
{
    public Board board;
    
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI scoreText;
    public Button restartButton;
    
    
    public GameState State { get; private set; } = GameState.Ready;

    private int _score = 0;
    
    private static readonly int[] LineScores = {
        0,    // 0줄
        100,  // 1줄
        300,  // 2줄
        500,  // 3줄
        800   // 4줄 
    };
    
    private void Start()
    {
        StartGame();
    }
    
    public void StartGame()
    {
        Time.timeScale = 1;
        
        _score = 0;
        State = GameState.Playing;

        UpdateScoreUI();
        gameOverText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);

        board.enabled = true;
    }
    public void OnGameOver()
    {
        Time.timeScale = 0;
        
        State = GameState.GameOver;

        gameOverText.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);

        board.enabled = false; 
    }

    public void OnRestartButton()
    {
        board.ResetBoard();
        StartGame();
    }

    public void AddScore(int linesCleared)
    {
        if (State != GameState.Playing) return;
        if (linesCleared <= 0) return;
        
        var clampedLines = Mathf.Clamp(linesCleared, 0, 4);
        _score += LineScores[clampedLines];

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"SCORE\n{_score}";
    }
}

    

