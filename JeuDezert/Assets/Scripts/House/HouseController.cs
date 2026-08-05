using UnityEngine;

public class HouseController : MonoBehaviour
{

    [Header("Gameplay")]
    public float max_health;
    public float current_health;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        current_health = max_health;
    }

    public void gettingTouch(float dmg){
        current_health -= dmg;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collider){
        //Debug.Log(collider.gameObject.name);
    }
}
