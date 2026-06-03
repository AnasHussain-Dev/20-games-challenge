using System.Collections;
using TMPro;
using UnityEngine;

namespace FlappyBird
{
	public class UIManager : MonoBehaviour
	{
		[SerializeField] private TMP_Text scoreText;
		[SerializeField] private GameObject gameoverUI;
		[SerializeField] private GameObject gameStartUI;



		private void Start()
		{
			if (FB_GameManager.Instance == null) return;
			FB_GameManager.Instance.OnScoreChanged += UpdateScoreText;
			FB_GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
		}

		private void OnDisable()
		{
			if (FB_GameManager.Instance == null) return;
			FB_GameManager.Instance.OnScoreChanged -= UpdateScoreText;
			FB_GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
		}

		private void HandleGameStateChanged(FB_GameManager.GameState state)
		{
			switch (state)
			{
				case FB_GameManager.GameState.None:
				break;
				case FB_GameManager.GameState.Menu:
				gameStartUI.SetActive(true);
				break;
				case FB_GameManager.GameState.Playing:
				gameStartUI.SetActive(false);
				gameoverUI.SetActive(false);
				break;
				case FB_GameManager.GameState.GameOver:
				break;
				default:
				break;
			}
		}

		private void UpdateScoreText(int score)
		{
			scoreText.text = score.ToString();
		}

	}
}