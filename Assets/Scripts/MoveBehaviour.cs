using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBehaviour : MonoBehaviour
{
    [SerializeField] private Vector3 _speedCharacter = new(0.1f, 0, 0);
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private Sprite _newSprite;
    // Start is called before the first frame update

    public void ChangeSpeed()
    {
	    _speedCharacter = _speedCharacter / 2;
    }


    void Start()
    {
        
    }

    // Update is called once per frame


    void Update()
    {
        if (Input.GetKey(KeyCode.A)) 
        {
	        transform.position -= _speedCharacter;
        }
        if (Input.GetKey(KeyCode.D)) 
        {
	        transform.position += _speedCharacter;
        }

        if (Input.GetKeyUp(KeyCode.R))
        {
	        _spriteRenderer.color = Color.red;
        }   
        if (Input.GetKeyUp(KeyCode.G))
        {
	        _spriteRenderer.color = Color.green;
        }      
        if (Input.GetKeyUp(KeyCode.Q))
        {
	        _spriteRenderer.sprite = _newSprite;
        }
        
        
    }

    void Move()
    {
        
    }
}
