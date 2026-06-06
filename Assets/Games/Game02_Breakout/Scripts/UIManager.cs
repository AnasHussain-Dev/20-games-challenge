using Breakout;
using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI scoreText;
	[SerializeField] private TextMeshProUGUI highscoreText;
	[SerializeField] private TextMeshProUGUI livesText;
	[SerializeField] private GameObject gameOverPanel;
	[SerializeField] private TextMeshProUGUI gameOverText;

	private void OnEnable()
	{
		GameManager.OnScoreChanged += UpdateScoreText;
		GameManager.OnhighscoreChanged += UpdateHighScoreText;
		GameManager.OnLivesChanged += UpdateLivesText;
		GameManager.OnGameWon += GameManager_OnGameWon;
		GameManager.OnGameLost += GameManager_OnGameLost;
	}

	private void OnDisable()
	{
		GameManager.OnScoreChanged -= UpdateScoreText;
		GameManager.OnhighscoreChanged -= UpdateHighScoreText;
		GameManager.OnLivesChanged -= UpdateLivesText;
		GameManager.OnGameWon -= GameManager_OnGameWon;
		GameManager.OnGameLost -= GameManager_OnGameLost;
	}

	private void GameManager_OnGameWon()
	{
		gameOverPanel.SetActive(true);
		gameOverText.text = "You Win!";
	}

	private void GameManager_OnGameLost()
	{
		gameOverPanel.SetActive(true);
		gameOverText.text = "Game Over!";
	}

	private void UpdateScoreText(int score)
	{
		scoreText.text = score.ToString();
	}

	private void UpdateHighScoreText(int highScore)
	{
		highscoreText.text = highScore.ToString();
	}	

	private void UpdateLivesText(int lives)
	{
		livesText.text = lives.ToString();
	}
}

