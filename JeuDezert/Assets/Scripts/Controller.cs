using System;
using UnityEngine;

public class Controller : MonoBehaviour
{
    Rigidbody2D rb;
    
    private float speed = 10f;
    private GameObject cam;
    [SerializeField] private Animator animator;
    private Vector2 lastInput;
    private bool wasMoving;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = GameObject.Find("Main Camera");


    }

    private void Update()
    {
        if (JoystickController.input.y > 0 || JoystickController.input.x > 0 || JoystickController.input.y < 0 || JoystickController.input.x < 0)
        {
            animator.SetBool("isMoving", true);
            wasMoving = true;
            Vector2 actualPositionAnimation = ReturnLastPositionForAnimation(JoystickController.input);
            animator.SetFloat("InputX", actualPositionAnimation.x);
            animator.SetFloat("InputY", actualPositionAnimation.y);

        }
        else
        {
            if (wasMoving)
            {
                animator.SetBool("isMoving", false);
                Vector2 formovement = ReturnLastPositionForAnimation(lastInput);
                animator.SetFloat("LastInputX", formovement.x);
                animator.SetFloat("LastInputY", formovement.y);
                wasMoving = false;
            }


        }

        lastInput = new Vector2(JoystickController.input.x, JoystickController.input.y);

    }

    void LateUpdate()
    {


        Debug.Log("Controller Update" + JoystickController.input);

        Vector2 direction = Vector2.up * JoystickController.input.y + Vector2.right * JoystickController.input.x;
        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
        cam.transform.position = new Vector3(transform.position.x, transform.position.y, cam.transform.position.z);
        

    }

    private Vector2 ReturnLastPositionForAnimation(Vector2 modifying)
    {
        Vector2 areturn = new Vector2(0, 0);
        if (modifying.x > 0.10) areturn += new Vector2(1, 0);
        if (modifying.y > 0.10) areturn += new Vector2(0, 1);
        if (modifying.x < -0.10) areturn += new Vector2(-1, 0);
        if (modifying.y < -0.10) areturn += new Vector2(0, -1);
        return areturn;

    }

   

    // Update is called once per frame
   
}
