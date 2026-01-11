using UnityEngine;

namespace DefaultNamespace
{
	public class DestroyedTile : BaseTile
	{
		protected override void DoSomething(Collider2D other)
		{
			gameObject.AddComponent<FloorTile>();
			Destroy(this);
		}
	}
}