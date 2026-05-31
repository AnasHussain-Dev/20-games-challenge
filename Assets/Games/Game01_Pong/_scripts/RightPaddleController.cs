using UnityEngine;
using UnityEngine.InputSystem;

namespace Pong
{
	public class RightPaddleController : MonoBehaviour
	{
		[SerializeField] private bool _isPlayerControlled = true;
		[SerializeField] private float _speed = 5f;
		[SerializeField] private float _aiReactionTime = 0.5f;

		[SerializeField] private Transform _ballTransform;

		private void Update()
		{
			if (PongGameManager.Instance.CurrentState != GameState.Playing) return;


			if (Keyboard.current.tKey.wasPressedThisFrame)
				_isPlayerControlled = !_isPlayerControlled;

			if (_isPlayerControlled)
			{
				PlayerMovement();
			}
			else
			{
				AIMovement();
			}
		}

		private void PlayerMovement()
		{
			float verticalInput = Keyboard.current.upArrowKey.isPressed ? 1f : Keyboard.current.downArrowKey.isPressed ? -1f : 0f;
			transform.Translate(_speed * Time.deltaTime * verticalInput * Vector3.left);
			transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -3.5f, 3.5f), transform.position.z);
		}

		private void AIMovement()
		{
			Vector3 ballPos = _ballTransform.position;
			float direction = ballPos.y > transform.position.y ? 1f : -1f;
			transform.Translate(_speed * _aiReactionTime * Time.deltaTime * direction * Vector3.left);
			transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -3.5f, 3.5f), transform.position.z);
		}
	}
}
