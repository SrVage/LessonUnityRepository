using UnityEngine;

public class DeleteArea : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Deletable")
		{
			Destroy(other.gameObject);
		}
	}
}
