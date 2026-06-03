using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlappyBird
{
	public class PlayerController : MonoBehaviour
	{

		public event Action OnJumpPerformed;

		private Rigidbody2D rb;
		private Animator animator;

		[SerializeField] private float jumpForce = 10f;
		[SerializeField] private float rotationSpeed = 5f;
		private float minRotation = -60f;
		private float maxRotation = 60f;

		private void Awake()
		{
			rb = GetComponent<Rigidbody2D>();
			rb.simulated = false;

			animator = GetComponentInChildren<Animator>();
			animator.speed = 0f;
		}

		private void Update()
		{
			if (FB_GameManager.Instance.CurrentState != FB_GameManager.GameState.Playing) return;

			if (!rb.simulated) rb.simulated = true;
			if (animator.speed == 0f) animator.speed = 1f;
			PlayerJump();
			PlayerRotation();
		}

		private void PlayerJump()
		{
			if (Keyboard.current.spaceKey.wasPressedThisFrame)
			{
				rb.linearVelocityY = 0f;
				rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
				OnJumpPerformed?.Invoke();
			}
		}

		private void PlayerRotation()
		{
			Vector3 rotation = transform.rotation.eulerAngles;
			rotation.z = rb.linearVelocity.y * rotationSpeed;
			rotation.z = Mathf.Clamp(rotation.z, minRotation, maxRotation);
			transform.rotation = Quaternion.Euler(rotation);
		}
	}
}