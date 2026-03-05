using UnityEngine;

public class Controller : MonoBehaviour
{

    private Vector2 reset_pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        reset_pos = transform.position;
        
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 mouse_pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mouseworldpoint = new Vector2(mouse_pos.x, mouse_pos.y);
        
        if (Input.GetMouseButton(0))
        {
            transform.position = mouseworldpoint;
        }
    }
}
