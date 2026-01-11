using System;
using UnityEngine;

namespace DefaultNamespace
{
	public class Tile : MonoBehaviour
	{
		[SerializeField] private TileType _tileType;

		private void Start()
		{
			switch (_tileType)
			{
				case TileType.Default:
					Debug.Log("Default Tile");
					break;
				case TileType.Floor:
					Debug.Log("Floor");
					break;
				case TileType.Wall:
					Debug.Log("Wall");
					break;
				case TileType.Fire:
					Debug.Log("Fire");
					break;
			}
		}
	}
}