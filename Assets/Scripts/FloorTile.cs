using UnityEngine;

namespace DefaultNamespace
{
	public class FloorTile : BaseTile
	{
		protected override void DoSomething(Collider2D other)
		{
			base.DoSomething(other);
			Debug.Log("FloorTile: \"" + tileType + "\"");
			if (other.TryGetComponent(out MoveBehaviour moveBehaviour))
			{
				moveBehaviour.ChangeSpeed();
			}
		}
	}
}