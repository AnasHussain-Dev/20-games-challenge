using Breakout;
using UnityEngine;
using UnityEngine.InputSystem;

public class Ball : MonoBehaviour, ITag
{
	public enum BallState
	{
		Idle,
		Lanched,
	}

	[SerializeField] private float _speed = 5f;
	[SerializeField] private float _speedIncreaseFactor = 1.01f;
	private float _initialSpeed;

	[SerializeField] private BallState _currentState = BallState.Idle;


	private Rigidbody2D _rb2d;

	public Tag Tag => Tag.Ball;

	private void Awake()
	{
		_rb2d = GetComponent<Rigidbody2D>();
		_initialSpeed = _speed;
	}

	private void Start()
	{
		ResetBall();
	}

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
		if (_currentState == BallState.Idle && GameManager.Instance.CurrenState == GameManager.GameState.Playing)
		{
			if (Keyboard.current.spaceKey.wasPressedThisFrame)
			{
				Launch();
			}
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (!collision.collider.CompareTag("Player") || GameManager.Instance.CurrenState != GameManager.GameState.Playing)
			return;
		BounceBallOnPaddle(collision);
		AudioManager.Instance.PlayBounceSound();
	}

	private void HandleGameStateChanged(GameManager.GameState state)
	{
		switch (state)
		{
			case GameManager.GameState.None:
			break;
			case GameManager.GameState.Playing:
			Launch();
			break;
			case GameManager.GameState.GameOver:
			ResetBall();
			break;
			default:
			break;
		}
	}

	public void Launch()
	{
		transform.SetParent(null);
		_currentState = BallState.Lanched;
		Vector2 moveDir = Vector2.up;
		moveDir.x = Random.Range(-0.2f, 0.2f);
		_rb2d.linearVelocity = moveDir * _speed;
	}

	public void ResetBall()
	{
		_currentState = BallState.Idle;
		transform.position = Vector2.zero;
		_rb2d.linearVelocity = Vector2.zero;
		_rb2d.angularVelocity = 0f;
		_speed = _initialSpeed;
		transform.position = GameManager.Instance.PlayerController.BallSpawnPos.position;
		transform.SetParent(GameManager.Instance.PlayerController.BallSpawnPos);
	}

	private void BounceBallOnPaddle(Collision2D collision)
	{
		Vector2 paddlePos = collision.transform.position;
		Vector2 contactPoint = collision.contacts[0].point;
		float offsetX = contactPoint.x - paddlePos.x;
		float normalizedOffsetX = offsetX / (collision.collider.bounds.size.x / 2);
		normalizedOffsetX = Mathf.Clamp(normalizedOffsetX, -0.99f, 0.99f);
		float directionY = 1f;
		Vector2 bounceDirection = new Vector2(normalizedOffsetX, directionY).normalized;

		if (bounceDirection == Vector2.zero)
		{
			bounceDirection = new Vector2(0, directionY);
		}

		_rb2d.linearVelocity = bounceDirection * _speed;
	}

	public void IncreaseSpeed()
	{
		_speed += _speedIncreaseFactor;
		_rb2d.linearVelocity = _rb2d.linearVelocity.normalized * _speed;
	}
}
