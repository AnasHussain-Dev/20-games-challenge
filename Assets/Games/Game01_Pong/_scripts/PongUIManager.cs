using System;
using TMPro;
using UnityEngine;

namespace Pong
{
	public class PongUIManager : MonoBehaviour
	{

		[SerializeField] private TMP_Text _leftPlayerScoreText;
		[SerializeField] private TMP_Text _rightPlayerScoreText;

		[SerializeField] private GameObject _gameStartPanel;
		[SerializeField] private GameObject _gameoverPanel;

		private void OnEnable()
		{
			PongGameManager.OnScoreChanged += UpdateScoreUI;
			PongGameManager.OnGameStateChanged += handleGameStateChanged;
		}

		private void OnDisable()
		{
			PongGameManager.OnScoreChanged -= UpdateScoreUI;
			PongGameManager.OnGameStateChanged -= handleGameStateChanged;
		}

		private void handleGameStateChanged(GameState state)
		{
			switch (state)
			{
				case GameState.Start:
					_gameoverPanel.SetActive(false);
				break;
				case GameState.Playing:
					_gameStartPanel.SetActive(false);
					_gameoverPanel.SetActive(false);
					UpdateScoreUI(0, 0);
				break;
				case GameState.GameOver:
					_gameoverPanel.SetActive(true);
				break;
				default:
				break;
			}
		}

		private void UpdateScoreUI(int leftScore, int rightScore)
		{
			_leftPlayerScoreText.text = leftScore.ToString();
			_rightPlayerScoreText.text = rightScore.ToString();
		}
	}
}
