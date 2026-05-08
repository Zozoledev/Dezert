using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal.Internal;


public class Controller : MonoBehaviour
{

    [Header("Movement")]
    
    [SerializeField] private float speed;
    Rigidbody2D rb;
    private GameObject cam;
    public static bool canMove = true;
    public InputActionReference moveAction;
    [SerializeField] private Vector2 direction = Vector2.zero;
    
    [Header("DEBUG")]
    [SerializeField] private bool debugButtonPress = false;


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

    private void OnEnable()
    {
        moveAction.action.performed += OnMoveActionPerfomed;
        moveAction.action.canceled += OnMoveActionCanceled;
        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.performed -= OnMoveActionPerfomed;
        moveAction.action.canceled -= OnMoveActionCanceled;
        moveAction.action.Disable();
    }

    private void OnMoveActionCanceled(InputAction.CallbackContext context)
    {
        direction = Vector2.zero;
        debugButtonPress = false;
    }

    private void OnMoveActionPerfomed(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
        //Debug.Log("DIRECTION = " + direction );
        debugButtonPress = true;
        

        
    }

    private void Update()
    {
        Debug.Log("CHECK DEBUG BUTTON = " + debugButtonPress + " AND DIRECTION = " + direction);
        if (!canMove)
        {
            transform.position = InsideHousePosition.transform.position;
        }

        if (direction != Vector2.zero)
        {
            rb.MovePosition(rb.position + direction * speed * Time.deltaTime);
        }

        lastInput = direction;

    }

    void FixedUpdate()
    {


        //Debug.Log("Controller Update" + JoystickController.input);

        // if (!canMove)
        // {
        //     rb.linearVelocity = Vector2.zero;
        //     rb.angularVelocity = 0;
        //     canMove = false;
        //     JoystickController.input = Vector3.zero;

        // }else{
        //     Vector2 direction = new Vector2(JoystickController.input.x, JoystickController.input.y);
        //     rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);

        // }

       

                
            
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
