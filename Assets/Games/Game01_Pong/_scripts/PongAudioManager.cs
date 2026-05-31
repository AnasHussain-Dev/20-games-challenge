using UnityEngine;

namespace Pong
{
	public class PongAudioManager : MonoBehaviour
	{
		public static PongAudioManager Instance { get; private set; }

		private AudioSource _audioSource;

		[SerializeField] private AudioClip _paddleHitClip;

		public static readonly string PaddleHitSound = "PaddleHit";

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
			}
			else
			{
				Instance = this;
			}

			_audioSource = GetComponent<AudioSource>();
		}

		public void PlaySound(string soundName)
		{
			_audioSource.PlayOneShot(GetAudioClipByName(soundName));
		}

		private AudioClip GetAudioClipByName(string soundName)
		{
			if (soundName == PaddleHitSound)
			{
				return _paddleHitClip;
			}
			return null;
		}
	}
}
