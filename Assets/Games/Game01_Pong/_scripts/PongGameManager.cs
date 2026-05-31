using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Pong
{
	public enum GameState
	{
		Start,
		Playing,
		GameOver
	}

	public class PongGameManager : MonoBehaviour
	{
		public static PongGameManager Instance { get; private set; }

		[SerializeField] private GameState _currentState = GameState.Start;
		public GameState CurrentState => _currentState;
		private GameState _previosGameState = GameState.Start;

		public static event Action<GameState> OnGameStateChanged;
		public static event Action<int, int> OnScoreChanged;

		private int _leftPlayerScore = 0;
		private int _rightPlayerScore = 0;
		public int WinningScore { get; private set; } = 5;

		[SerializeField] private GameObject _ball;


		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
			}
			else
			{
				Instance = this;
			}
		}

		private void Update()
		{
			switch (_currentState)
			{
				case GameState.Start:
				if (Keyboard.current.spaceKey.wasPressedThisFrame)
					ChangeGameState(GameState.Playing);
				break;
				case GameState.Playing:
				if (_previosGameState == _currentState) return;
				_previosGameState = _currentState;
				_ball.SetActive(true);
				_leftPlayerScore = 0;
				_rightPlayerScore = 0;
				OnScoreChanged?.Invoke(_leftPlayerScore, _rightPlayerScore);
				break;
				case GameState.GameOver:
				if (Keyboard.current.spaceKey.wasPressedThisFrame)
				{
					RestartGame();
					break;
				}
				if (_previosGameState == _currentState) return;
				_previosGameState = _currentState;
				_ball.SetActive(false);
				break;
				default:
				break;
			}
		}

		public void ChangeGameState(GameState newState)
		{
			_currentState = newState;
			OnGameStateChanged?.Invoke(_currentState);
		}

		public void IncreaseLeftPlayerScore()
		{
			_leftPlayerScore++;
			OnScoreChanged?.Invoke(_leftPlayerScore, _rightPlayerScore);
		}

		public void IncreaseRightPlayerScore()
		{
			_rightPlayerScore++;
			OnScoreChanged?.Invoke(_leftPlayerScore, _rightPlayerScore);
		}

		public int GetMaxScore()
		{
			return Mathf.Max(_leftPlayerScore, _rightPlayerScore);
		}

		public void RestartGame()
		{
			ChangeGameState(GameState.Playing);
		}

	}
}
