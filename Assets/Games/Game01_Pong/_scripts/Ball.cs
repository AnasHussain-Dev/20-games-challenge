using System;
using System.Collections;
using UnityEngine;

namespace Pong
{
	public class Ball : MonoBehaviour
	{
		[SerializeField] private float _speed = 5f;
		[SerializeField] private float _speedIncreaseFactor = 1.01f;
		private float _initialSpeed;

		private Rigidbody2D _rb2d;
		private bool _isResetting = false;
		private const string leftWallName = "Left Wall Collider";
		private const string rightWallName = "Right Wall Collider";

		private const string leftPaddleName = "Left Paddle";
		private const string rightPaddleName = "Right Paddle";

		private void Awake()
		{
			_rb2d = GetComponent<Rigidbody2D>();
			_initialSpeed = _speed;
		}

		private void OnEnable()
		{
			StartCoroutine(ResetAndLaunch());
		}

		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (collision.gameObject.name == leftPaddleName || collision.gameObject.name == rightPaddleName)
			{
				BounceBallOnPaddle(collision);
				PongAudioManager.Instance.PlaySound(PongAudioManager.PaddleHitSound);
			}
		}

		private void BounceBallOnPaddle(Collision2D collision)
		{
			Vector2 paddlePos = collision.transform.position;
			Vector2 contactPoint = collision.contacts[0].point;
			float offsetY = contactPoint.y - paddlePos.y;
			float normalizedOffsetY = offsetY / (collision.collider.bounds.size.y / 2);
			normalizedOffsetY = Mathf.Clamp(normalizedOffsetY, -0.9f, 0.9f);
			float directionX = transform.position.x > paddlePos.x ? 1f : -1f;
			Vector2 bounceDirection = new Vector2(directionX, normalizedOffsetY).normalized;

			_speed *= _speedIncreaseFactor;

			if (bounceDirection == Vector2.zero)
			{
				bounceDirection = new Vector2(directionX, 0);
			}

			_rb2d.linearVelocity = bounceDirection * _speed;
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{

			if (_isResetting) return;

			if (collision.gameObject.name == rightWallName)
			{
				PongGameManager.Instance.IncreaseLeftPlayerScore();
			}
			else if (collision.gameObject.name == leftWallName)
			{
				PongGameManager.Instance.IncreaseRightPlayerScore();
			}

			if (PongGameManager.Instance.GetMaxScore() >= PongGameManager.Instance.WinningScore)
			{
				PongGameManager.Instance.ChangeGameState(GameState.GameOver);
			}
			_isResetting = true;
			StartCoroutine(ResetAndLaunch());
		}

		private IEnumerator ResetAndLaunch()
		{
			ResetBall();
			yield return new WaitForSeconds(1f);
			LaunchBall();
			_isResetting = false;
		}


		private void ResetBall()
		{
			_rb2d.linearVelocity = Vector2.zero;
			transform.position = Vector3.zero;
			_speed = _initialSpeed;
		}

		private void LaunchBall()
		{
			Vector2 initialDirection = UnityEngine.Random.value < 0.5f ? Vector2.left : Vector2.right;
			initialDirection.y = UnityEngine.Random.Range(-1f, 1f);
			_rb2d.linearVelocity = _speed * initialDirection.normalized;
		}

	}
}