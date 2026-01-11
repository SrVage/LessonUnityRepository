using System;
using UnityEngine;

namespace DefaultNamespace
{
	public class PlayerSpawner : MonoBehaviour
	{
		[SerializeField] private GameObject _playerPrefab;
		[SerializeField] private Transform _spawnPosition;

		private void Awake()
		{
			Instantiate(_playerPrefab, _spawnPosition.position, Quaternion.identity);
		}
	}
}