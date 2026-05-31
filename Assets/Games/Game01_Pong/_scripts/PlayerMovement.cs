using UnityEngine;
using UnityEngine.InputSystem;

namespace Pong
{
	public class PlayerMovement : MonoBehaviour
	{
		[SerializeField] private float _speed = 5f;

		private void Update()
		{
			if (PongGameManager.Instance.CurrentState != GameState.Playing) return;

			float vertivalInput = Keyboard.current.wKey.isPressed ? 1f : Keyboard.current.sKey.isPressed ? -1f : 0f;
			transform.Translate(_speed * Time.deltaTime * vertivalInput * Vector3.left);
			transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -3.5f, 3.5f), transform.position.z);
		}
	}
}