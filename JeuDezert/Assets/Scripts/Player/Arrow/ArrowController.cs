using UnityEngine;

public class ArrowController : MonoBehaviour
{

    [Header("GETTER")]
    public GameObject maison;
    public GameObject fleche;


    [Header("SETTINGS")]
    public float rayonOrbite = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(!Controller.IsInHouse){
            fleche.SetActive(true);
            Vector2 direction = (maison.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(-direction.x, direction.y) * Mathf.Rad2Deg;

            //fleche.transform.position = transform.position + (Vector3)(direction * rayonOrbite);
            fleche.transform.rotation = Quaternion.Euler(0, 0, angle);

        }else{
            fleche.SetActive(false);
        }
        
    }
}
