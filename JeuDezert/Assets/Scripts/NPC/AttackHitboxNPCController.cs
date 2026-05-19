using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class AttackHitboxNPCController : MonoBehaviour
{

    [SerializeField] private List<GameObject> posHitbox = new List<GameObject>();
    [SerializeField] private Animator animator;
    private enum Direction 
    {
        
        Droite,
        Gauche,
        Haut,
        Bas

    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posHitbox.Clear();
        for(int i = 1; i < transform.childCount; i++)
        {
            posHitbox.Add(transform.GetChild(i).gameObject);
            posHitbox[i-1].SetActive(false);
        }
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = new Vector2 (animator.GetFloat("MovingX"), animator.GetFloat("MovingY"));
        
        //Debug.Log("VOICI LA DIRECTION " + direction + "plus si il attaque" + isAttacking);

    
           
            if(direction == Vector2.zero || direction.x ==  1)
            {
                posHitbox[(int)Direction.Droite].SetActive(true);
            }
            else
            {
                posHitbox[(int)Direction.Droite].SetActive(false);
            }

            if(direction.x ==  -1)
            {
                posHitbox[(int)Direction.Gauche].SetActive(true);
            }
            else
            {
                posHitbox[(int)Direction.Gauche].SetActive(false);
            }

            if(direction.y ==  1)
            {
                posHitbox[(int)Direction.Haut].SetActive(true);
            }
            else
            {
                posHitbox[(int)Direction.Haut].SetActive(false);
            }

            if( direction.y == -1)
            {
                posHitbox[(int)Direction.Bas].SetActive(true);
            }
            else
            {
                posHitbox[(int)Direction.Bas].SetActive(false);
            }

    }
        

    
}
