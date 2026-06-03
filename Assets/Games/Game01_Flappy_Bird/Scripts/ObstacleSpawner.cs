using UnityEngine;

namespace FlappyBird
{
	public class ObstacleSpawner : MonoBehaviour
	{
		[SerializeField] private GameObject pipePrefab;
		[SerializeField] private float spawnRate = 2f;

		private float timer;

		void Update()
		{
			if (FB_GameManager.Instance.CurrentState != FB_GameManager.GameState.Playing) return;
			timer -= Time.deltaTime;
			if (timer <= 0f)
			{
				SpawnPipe();
				timer += spawnRate;
			}
		}

		private void SpawnPipe()
		{
			Instantiate(pipePrefab, transform.position, Quaternion.identity);
		}
	}
}