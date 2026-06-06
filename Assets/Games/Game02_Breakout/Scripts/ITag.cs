using UnityEngine;

namespace Breakout
{
	public enum Tag
	{
		Ball,
		Brick,
		Paddle,
	}

	public interface ITag
	{
		public Tag Tag { get; }
	}
}
