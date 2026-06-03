using UnityEngine;

namespace FlappyBird
{
	public class GameOverOnCollision : MonoBehaviour
	{
		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (collision.gameObject.CompareTag("Player"))
			{
				FB_GameManager.Instance.GameOver();
			}
		}
	}
}