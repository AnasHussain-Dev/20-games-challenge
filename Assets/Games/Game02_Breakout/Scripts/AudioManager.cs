using UnityEngine;

namespace Breakout
{
	public class AudioManager : MonoBehaviour
	{
		private AudioSource musicAudioSource;
		[SerializeField] private AudioClip brickBreakClip;
		[SerializeField] private AudioClip bounceClip;

		public static AudioManager Instance { get; private set; }

		private void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
			}
			else
			{
				Destroy(gameObject);
				return;
			}

			musicAudioSource = GetComponent<AudioSource>();
		}

		public void PlayBrickBreakSound() => musicAudioSource.PlayOneShot(brickBreakClip);

		public void PlayBounceSound() => musicAudioSource.PlayOneShot(bounceClip);
	}
}
