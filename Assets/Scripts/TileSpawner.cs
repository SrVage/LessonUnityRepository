using UnityEngine;

namespace DefaultNamespace
{
	public class TileSpawner : MonoBehaviour
	{
		[SerializeField] private GameObject _tilePrefab;
		[SerializeField] private Transform _spawnPoint;
		[SerializeField] private float _spawnIntervalX;
		[SerializeField] private float _spawnIntervalY;
		//Добавить массив тайлов
		private int[,] _map =
		{
			{1, 1, 1, 1},
			{1, 1, 1, 1},
			{1, 1, 1, 1},
			{1, 1, 1, 1}
		};

		private void Awake()
		{
			int rows = _map.GetUpperBound(0) + 1;
			int columns = _map.Length / rows;

			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					float offset = 0;
					if (i % 2 == 0)
					{
						offset = _spawnIntervalX / 2; //Вынести значение в поле
					}
					if (_map[i, j] == 1) //Расширить разнообразие тайлов
					{
						Vector2 position = new Vector2(j *_spawnIntervalX + offset, -i*_spawnIntervalY);
						Instantiate(_tilePrefab, position, Quaternion.identity);
					}
				}
			}
		}
	}
}