using UnityEngine;

namespace Breakout
{
	public class Brick : MonoBehaviour, ITag
	{
		public Tag Tag => Tag.Brick;

		private void OnCollisionExit2D(Collision2D collision)
		{
			GameManager.Instance.AddScore(10);
			GameManager.Instance.DecreaseBricksRemaining();
			AudioManager.Instance.PlayBrickBreakSound();
			Ball ball = collision.gameObject.GetComponent<Ball>();
			if (ball != null)
			{
				ball.IncreaseSpeed();
			}
			Destroy(gameObject);
		}
	}
}
