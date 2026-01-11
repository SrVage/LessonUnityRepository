using UnityEngine;

namespace DefaultNamespace
{
	public abstract class BaseTile : MonoBehaviour
	{
		[SerializeField] protected TileType tileType;
		private void OnTriggerEnter2D(Collider2D other)
		{
			if (!other.tag.Equals("Player"))
				return;

			DoSomething(other);
		}

		protected virtual void DoSomething(Collider2D other)
		{
			Debug.LogWarning("Base tile");
		}
	}
}