using UnityEngine;

public class Controller : MonoBehaviour
{
    Rigidbody2D rb;
    
    private float speed = 10f;
    private GameObject cam;
    [SerializeField] private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = GameObject.Find("Main Camera");


    }

    private void Update()
    {
        
     
    }

    // Update is called once per frame
    void LateUpdate()
    {

       
        Debug.Log("Controller Update" + JoystickController.input);
        Vector2 direction = Vector2.up * JoystickController.input.y + Vector2.right * JoystickController.input.x;
        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
        cam.transform.position = new Vector3(transform.position.x, transform.position.y, cam.transform.position.z);


    }
}
