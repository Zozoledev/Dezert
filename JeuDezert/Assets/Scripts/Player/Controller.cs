using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal.Internal;
using Unity.VisualScripting;



public class Controller : MonoBehaviour
{

    [Header("Movement")]  
        [SerializeField] private float speed;
        private Rigidbody2D rb;
        private GameObject cam;
        public InputActionReference moveAction;
        [SerializeField] private Vector2 direction = Vector2.zero;
    
    [Header("Animation")]
        [SerializeField] private Animator animator;
        [SerializeField]private Vector2 lastInput;
        [SerializeField]private bool isMoving;
        public static bool pressAttack = false;

    [Header("Teleportation")]
        [SerializeField] private GameObject startPosition;
        [SerializeField] private GameObject InsideHousePosition;

    [Header("MENU")]
        [SerializeField] private GameObject menuUpgrade;
        [SerializeField] private GameObject cursor;

    [Header("Gameplay")]
        public static float damage = 10f;
        public static float maxHealth = 30f;
        public static float health = maxHealth;
        public static bool IsInHouse = false;
        public static float TrashCount = 0f;





    public static void healPlayer(float heal){
        health = Math.Clamp(health + heal, 0, maxHealth);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = GameObject.Find("Main Camera");
        transform.position = startPosition.transform.position;
        cursor = GameObject.Find("CURSOR");

        pressAttack = false;

       
        IsInHouse = false;

   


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
        Vector2 lastDirectionRound = ReturnLastPositionForAnimation(lastInput);
        direction = Vector2.zero;
        isMoving = false;

        animator.SetFloat("LastInputX", lastDirectionRound.x);
        animator.SetFloat("LastInputY", lastDirectionRound.y);
        animator.SetBool("isMoving", false);
        
    }

    private void OnMoveActionPerfomed(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
        isMoving = true;  
    }

    private void Update()
    {
        

        if (isMoving)
        {
            Vector2 directionRound = ReturnLastPositionForAnimation(direction);
            animator.SetFloat("InputX", directionRound.x);
            animator.SetFloat("InputY", directionRound.y);
            animator.SetBool("isMoving", true);
        }
        animator.SetBool("isAttacking", pressAttack);
        

        if (pressAttack)
        {
            transform.GetChild(0).localScale = new Vector3(2.5f, 2.5f, 1f);

        }
        else
        {
            transform.GetChild(0).localScale = new Vector3(13f, 13f, 1f);
        }

        lastInput = direction;

        if(health <= 0){
            Spawner.CanSpawn = false;
            GameObject spawn = GameObject.Find("Zombie(Clone)");
            while(spawn != null){
                DestroyImmediate(spawn);
                spawn = GameObject.Find("Zombie(Clone)");
            }
            transform.position = startPosition.transform.position;
            health = maxHealth;
            Spawner.CanSpawn = true;
        }
        
      

    }

    void FixedUpdate()
    {
        if (direction != Vector2.zero)
        {
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
            
        
        }
    }

    private Vector2 ReturnLastPositionForAnimation(Vector2 modifying)
    {
        Vector2 areturn = new Vector2(0, 0);
        if (modifying.x > 0.30) areturn += new Vector2(1, 0);
        if (modifying.y > 0.30) areturn += new Vector2(0, 1);
        if (modifying.x < -0.30) areturn += new Vector2(-1, 0);
        if (modifying.y < -0.30) areturn += new Vector2(0, -1);
        return areturn;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.gameObject.name == "EnterHouse")
        { 
            transform.position = InsideHousePosition.transform.position;
            IsInHouse = true;
        }
        if (collision.gameObject.name == "ExitHouse")
        {
            transform.position = startPosition.transform.position;
            IsInHouse = false;
        }
        if (collision.gameObject.name == "Etablie")
        {
            menuUpgrade.SetActive(true);
            transform.position = InsideHousePosition.transform.position;
            

        } 
       

    }

    public static void gettingTouch(float dmg)
    {
        health -= dmg;
    }



    // Update is called once per frame

}
