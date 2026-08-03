using UnityEngine;

public class HealthBarHouseController : MonoBehaviour
{
    [Header("GameObject Getter")]
    public GameObject GO_HouseHealthBar;
   

    [Header("Info")]
    public float max_health;
    public float current_health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GO_HouseHealthBar = GameObject.Find("HouseHealthBar");
        
        current_health = max_health;
    }

    // Update is called once per frame
    void Update()
    {
        GO_HouseHealthBar.transform.localScale = new Vector3(current_health / max_health, 1f, 1f);
    }
}
