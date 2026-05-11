using UnityEngine;

public class TargttingSomeone : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "Zombie(Clone)")
        {
            FollowPlayerNPC zombie = collision.gameObject.GetComponent<FollowPlayerNPC>();
            zombie.GettingTouch();
        }
    }

}
