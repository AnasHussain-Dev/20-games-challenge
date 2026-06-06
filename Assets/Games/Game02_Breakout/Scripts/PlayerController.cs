using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Breakout
{
	public class PlayerController : MonoBehaviour
	{
		[SerializeField] private float _moveSpeed = 5f;
		[SerializeField] private GameObject _ballPrefab;

		[SerializeField] private float _minXBoundary = -7.5f;
		[SerializeField] private float _maxXBoundary = 7.5f;

		public Transform BallSpawnPos;

		private void OnEnable()
		{
			GameManager.OnGameStateChanged += HandleGameStateChanged;
		}

		private void OnDisable()
		{
			GameManager.OnGameStateChanged -= HandleGameStateChanged;
		}

		private void Update()
		{
			PlayerMovement();
		}

		private void HandleGameStateChanged(GameManager.GameState state)
		{
			switch (state)
			{
				case GameManager.GameState.None:
				break;

				case GameManager.GameState.Playing:
				break;

				case GameManager.GameState.GameOver:
				break;

				default:
				break;
			}

		}

		private void PlayerMovement()
		{
			float moveInput = Keyboard.current.aKey.isPressed ? -1f : Keyboard.current.dKey.isPressed ? 1f : 0f;
			transform.Translate(_moveSpeed * moveInput * Time.deltaTime * Vector2.right);
			transform.position = new Vector3(Mathf.Clamp(transform.position.x, _minXBoundary, _maxXBoundary), transform.position.y, transform.position.z);
		}

	}
}
