using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Breakout
{
	public class GameManager : MonoBehaviour
	{
		public enum GameState
		{
			None,
			Playing,
			GameOver
		}
#if UNITY_EDITOR
		[SerializeField] private TMPro.TextMeshProUGUI debugText;
#endif

		public static GameManager Instance { get; private set; }
		public PlayerController PlayerController { get; private set; }

		private int _currentScore;
		private int _highScore;
		private int _lives = 3;
		[SerializeField]private int _bricksRemaining = 128;

		public GameState CurrenState { get; private set; } = GameState.None;
		private GameState previousState;

		public static event Action<GameState> OnGameStateChanged;
		public static event Action<int> OnScoreChanged;
		public static event Action<int> OnhighscoreChanged;
		public static event Action<int> OnLivesChanged;
		public static event Action<int> OnBricksRemainingChanged;
		public static event Action OnGameWon;
		public static event Action OnGameLost;

		private void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
			}
			else
			{
				Destroy(gameObject);
				return;
			}
			PlayerController = FindFirstObjectByType<PlayerController>();
			_highScore = PlayerPrefs.GetInt("HighScore", 0);
			_currentScore = 0;
		}

		private void Start()
		{
			if(_highScore > 0)
			{
				OnhighscoreChanged?.Invoke(_highScore);
			}
		}

		private void Update()
		{
#if UNITY_EDITOR
			debugText.text = $"State: {CurrenState}\nScore: {_currentScore}\nHigh Score: {_highScore}\nLives: {_lives}";
#endif
			if (Keyboard.current.spaceKey.wasPressedThisFrame)
			{
				if (CurrenState == GameState.None)
				{
					StartGame();
				}
			}

			//for state change events
			if (previousState != CurrenState)
			{
				switch (CurrenState)
				{
					case GameState.None:
					break;
					case GameState.Playing:
					break;
					case GameState.GameOver:
						GameOver();
					break;
					default:
					break;
				}
			}

			previousState = CurrenState;
		}


		private void StartGame()
		{
			_currentScore = 0;
			_lives = 3;
			ChangeGameState(GameState.Playing);
		}

		public void AddScore(int points)
		{
			_currentScore += points;
			OnScoreChanged?.Invoke(_currentScore);
			if (_currentScore > _highScore)
			{
				_highScore = _currentScore;
				OnhighscoreChanged?.Invoke(_highScore);
				PlayerPrefs.SetInt("HighScore", _highScore);
			}
		}

		private void ChangeGameState(GameState state)
		{
			CurrenState = state;
			OnGameStateChanged?.Invoke(state);
		}

		public void LoseLife()
		{
			_lives--;
			OnLivesChanged?.Invoke(_lives);
			if (_lives <= 0)
			{
				GameOver();
			}
		}

		public void GameOver(bool won = false)
		{
			ChangeGameState(GameState.GameOver);
			if (won)
			{
				OnGameWon?.Invoke();
			}
			else
			{
				OnGameLost?.Invoke();
			}
			GameOverSequence();
		}

		async void GameOverSequence()
		{
			await System.Threading.Tasks.Task.Delay(3000);
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}

		internal void DecreaseBricksRemaining()
		{
			_bricksRemaining--;
			OnBricksRemainingChanged?.Invoke(_bricksRemaining);
			if (_bricksRemaining <= 0)
			{
				GameOver(true);
			}
		}
	}
}
