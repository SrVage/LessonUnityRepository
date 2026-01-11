using UnityEngine;

namespace TestScripts
{
	public class Generator : MonoBehaviour
	{
		private const float X_OFFSET = 1.5f;
		private const float Y_OFFSET = 0.45f;
		private const float COLUMNS_OFFSET = 0.75f;
		[SerializeField] private GameObject _tilePrefab;
		private int[,] _map =
		{
			{ 1, 1, 1, 1 },
			{ 1, 1, 0, 0 },
			{ 1, 1, 1, 1 },
			{ 1, 1, 1, 1 },
		};

		private void Awake()
		{
			int rows = _map.GetUpperBound(0) + 1;
			int columns = _map.Length / rows;
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					if (i % 2 == 0)
					{
						if (_map[i, j] == 1)
						{
							Instantiate(_tilePrefab, new Vector3(j * X_OFFSET, i * Y_OFFSET, 0), Quaternion.identity);
						}
					}
					else
					{
						if (_map[i, j] == 1)
						{
							Instantiate(_tilePrefab, new Vector3(j * X_OFFSET + COLUMNS_OFFSET, i * Y_OFFSET, 0), Quaternion.identity);
						}
					}
					
				}
			}
		}
	}
}