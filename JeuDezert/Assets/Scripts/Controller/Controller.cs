using System;
using UnityEngine;
using UnityEngine.Rendering;

public class Controller : MonoBehaviour
{

    [Header("Movement")]
    Rigidbody2D rb;
    [SerializeField] private float speed;
    private GameObject cam;
    public static bool canMove = true;


    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField]private Vector2 lastInput;
    [SerializeField]private bool wasMoving;
    public static bool pressAttack;

    [Header("Teleportation")]
    [SerializeField] private GameObject startPosition;
    [SerializeField] private GameObject InsideHousePosition;

    [Header("MENU")]
    [SerializeField] private GameObject menuUpgrade;
    [SerializeField] private GameObject cursor;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = GameObject.Find("Main Camera");
        transform.position = startPosition.transform.position;
        cursor = GameObject.Find("CURSOR");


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

        if (!canMove)
        {
            transform.position = InsideHousePosition.transform.position;
        }

        lastInput = new Vector2(JoystickController.input.x, JoystickController.input.y);

    }

    void FixedUpdate()
    {


        //Debug.Log("Controller Update" + JoystickController.input);

        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0;
            canMove = false;
            JoystickController.input = Vector3.zero;

        }else{
            Vector2 direction = new Vector2(JoystickController.input.x, JoystickController.input.y);
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);

        }

                
            
            //cam.transform.position = new Vector3(transform.position.x, transform.position.y, cam.transform.position.z);
      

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.gameObject.name == "EnterHouse") transform.position = InsideHousePosition.transform.position;
        if (collision.gameObject.name == "ExitHouse") transform.position = startPosition.transform.position;
        if (collision.gameObject.name == "Etablie") menuUpgrade.SetActive(true);
            
        

    }



    // Update is called once per frame

}
