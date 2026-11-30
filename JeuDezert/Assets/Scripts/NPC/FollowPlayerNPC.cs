using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;



public class FollowPlayerNPC : MonoBehaviour
{
    [Header("Info Player")]
    [SerializeField] private GameObject PlayerPosition;

    [Header("Info House")]
    [SerializeField] private GameObject HousePosition;
    public DayController DayController;
    public HouseController HouseScripts;
  

    [Header("INFO NPC")]
    [SerializeField] private float speed;
    [SerializeField] private Vector2 lastPosition;
    [SerializeField] private Animator animator;

    [Header("Gameplay")]
    public float life = 20f;
    private Bar healthbar;

    public float dmg = 5f;
    public List<GameObject> ItemCollection;
    public bool CanAttack;
    public bool ApplyingDMG;

    public bool TowardHouse; // pour que le npc s'arrete quand il est dans la hitbox de la maison
    
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        lastPosition = transform.position;
        PlayerPosition = GameObject.Find("Player");
        HousePosition = GameObject.Find("HouseColision");
        healthbar = GetComponentInChildren<Bar>();
        CanAttack = true;
        ApplyingDMG = false;

        /* Getting Scritps*/
        DayController = HousePosition.GetComponent<DayController>();
        HouseScripts = HousePosition.GetComponent<HouseController>();


        
       
        
    }

    public void GettingTouch()
    {
        life -= Controller.damage;
        healthbar.Change(-(int)Controller.damage);
    }

    public Vector2 ForWalkingAnimation() { 
       
        Vector2 whereHeMoved = new Vector2 (0,0);

        if (lastPosition.x > transform.position.x) whereHeMoved += new Vector2(-1,0);
        else if (lastPosition.x < transform.position.x) whereHeMoved += new Vector2(1, 0); 
     

        if (lastPosition.y > transform.position.y) whereHeMoved += new Vector2(0, -1);
        else if (lastPosition.y < transform.position.y) whereHeMoved += new Vector2(0, 1);
       
        return whereHeMoved;


    } 

    public double HowFarFromPlayer(){
        Vector2 player = PlayerPosition.transform.position;
        return Math.Sqrt((player.x - transform.position.x) * (player.x - transform.position.x) + (player.y - transform.position.y) * (player.y - transform.position.y));


    }

    void OnDestroy(){

    }

    private System.Collections.IEnumerator ResetReceiveDamage()
    {
        yield return new WaitForSeconds(2f); 
        CanAttack = true;
    }

    // Update is called once per frame
    void Update()
    {

        if(TowardHouse && !DayController.IsItDay && CanAttack){
            ApplyingDMG = true;
        }

        if(ApplyingDMG){
            if(DayController.IsItDay){
                Controller.gettingTouch(dmg);            

            }else{
                HouseScripts.gettingTouch(dmg);
            }
            CanAttack = false;
            ApplyingDMG = false;
            StartCoroutine(ResetReceiveDamage());
            
        }

       
       if(!Controller.IsInHouse && DayController.IsItDay && HowFarFromPlayer() < 15f)
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(PlayerPosition.transform.position.x, PlayerPosition.transform.position.y), speed * Time.deltaTime);

        if(!DayController.IsItDay && !TowardHouse){
            transform.position = Vector2.MoveTowards(transform.position, HousePosition.transform.position, speed * Time.deltaTime);
        }


        Vector2 whereHeMoved = ForWalkingAnimation();
        animator.SetFloat("MovingX", whereHeMoved.x);
        animator.SetFloat("MovingY", whereHeMoved.y);
        

        lastPosition = transform.position;

        if(life <= 0f) {
            if(ItemCollection != null ||  ItemCollection.Count > 0){  
                Instantiate(ItemCollection[Random.Range(0, ItemCollection.Count)], 
                new Vector3(lastPosition.x, lastPosition.y, 0),
                Quaternion.identity);
            }
            Destroy(transform.gameObject);
        }




    }

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.name == "HouseColision") TowardHouse = true;
    }

    private void OnTriggerExit2D(Collider2D collision){
         if(collision.gameObject.name == "HouseColision") TowardHouse = false;
    }
}
