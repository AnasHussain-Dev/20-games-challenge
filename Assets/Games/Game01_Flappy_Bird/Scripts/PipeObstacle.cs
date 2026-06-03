using UnityEngine;

namespace FlappyBird
{
	public class PipeObstacle : MonoBehaviour
	{
		[SerializeField] private float moveSpeed = 2f;
		[SerializeField] private float minY, maxY;

		private void Start()
		{
			float randomY = Random.Range(minY, maxY);
			transform.position = new Vector3(transform.position.x, randomY, transform.position.z);
		}

		private void Update()
		{
			transform.position += Vector3.left * moveSpeed * Time.deltaTime;
			if (transform.position.x < -10f)
			{
				Destroy(gameObject);
			}
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			if (collision.gameObject.CompareTag("Player"))
			{
				FB_GameManager.Instance.AddScore(1);
			}
		}
	}
}