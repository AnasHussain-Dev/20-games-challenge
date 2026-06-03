using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FlappyBird
{
	public class FB_GameManager : MonoBehaviour
	{
		public enum GameState
		{
			None,
			Menu,
			Playing,
			GameOver
		}

		public static FB_GameManager Instance { get; private set; }
		[SerializeField] private PlayerController playerController;

		public int Score { get; private set; } = 0;

		public GameState CurrentState { get; private set; } = GameState.Menu;
		private GameState previosState = GameState.None;

		public event Action<int> OnScoreChanged;
		public event Action<GameState> OnGameStateChanged;

		private void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
				print("Game Manager Instance Created.");
			}
			else
			{
				Destroy(gameObject);
			}
			ChangeGameState(GameState.Menu);
		}

		private void Update()
		{
			switch (CurrentState)
			{
				case GameState.None:
				break;
				case GameState.Menu:
				if (Keyboard.current.spaceKey.wasPressedThisFrame)
				{
					StartGame();
				}
				if (previosState == CurrentState) break;
				ResetScore();
				break;
				case GameState.Playing:
				break;
				case GameState.GameOver:
				if (previosState == CurrentState) break;
				GameOver();
				break;
				default:
				break;
			}

			previosState = CurrentState;
		}

		public void AddScore(int points)
		{
			Score += points;
			OnScoreChanged?.Invoke(Score);
		}

		public void ResetScore()
		{
			Score = 0;
			OnScoreChanged?.Invoke(Score);
		}

		public void StartGame()
		{
			ChangeGameState(GameState.Playing);
			playerController.enabled = true;
		}

		public void GameOver()
		{
			ChangeGameState(GameState.GameOver);
			playerController.enabled = false;
			StartCoroutine(GameOverSequence());
		}

		private IEnumerator GameOverSequence()
		{
			yield return new WaitForSeconds(1f);
			Time.timeScale = 0f;
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
			Time.timeScale = 1f;
		}

		private void ChangeGameState(GameState newState)
		{
			CurrentState = newState;
			OnGameStateChanged?.Invoke(newState);
			print("Game State Changed to: " + newState);
		}
	}
}