using UnityEngine;

namespace Breakout
{
	public class TakeDamageOnTriggerEnter : MonoBehaviour
	{
		private void OnTriggerEnter2D(Collider2D collision)
		{
			Ball ball = collision.GetComponent<Ball>();
			if (ball == null) return;
			GameManager.Instance.LoseLife();

			if (GameManager.Instance.CurrenState != GameManager.GameState.Playing) return;
			ball.ResetBall();
		}
	}
}
