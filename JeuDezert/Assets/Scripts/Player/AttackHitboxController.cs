using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class AttackHitboxController : MonoBehaviour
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
        for(int i = 1; i < transform.childCount - 1; i++)
        {
            posHitbox.Add(transform.GetChild(i).gameObject);
            posHitbox[i-1].SetActive(false);
        }
        animator = transform.GetChild(0).gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = new Vector2 (animator.GetFloat("InputX"), animator.GetFloat("InputY"));
        bool isAttacking = animator.GetBool("isAttacking");
        //Debug.Log("VOICI LA DIRECTION " + direction + "plus si il attaque" + isAttacking);

        if (isAttacking)
        {
           
            if(direction == Vector2.zero || direction.x >=  0.25f)
            {
                posHitbox[(int)Direction.Droite].SetActive(true);
            }
            else
            {
                posHitbox[(int)Direction.Droite].SetActive(false);
            }

            if(direction.x <=  -0.25f)
            {
                posHitbox[(int)Direction.Gauche].SetActive(true);
            }
            else
            {
                posHitbox[(int)Direction.Gauche].SetActive(false);
            }

            if(direction.y >=  0.25f)
            {
                posHitbox[(int)Direction.Haut].SetActive(true);
            }
            else
            {
                posHitbox[(int)Direction.Haut].SetActive(false);
            }

            if( direction.y <= -0.25f)
            {
                posHitbox[(int)Direction.Bas].SetActive(true);
            }
            else
            {
                posHitbox[(int)Direction.Bas].SetActive(false);
            }

        }
        else
        {
            foreach(GameObject hitbox in posHitbox)
            {
                hitbox.SetActive(false);
            }
        }

    }
}
