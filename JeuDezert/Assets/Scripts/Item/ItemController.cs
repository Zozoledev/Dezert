
using System.Reflection;
using UnityEngine;

public class ItemController : MonoBehaviour
{

    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void UseItem(string itemName){
        itemName = itemName.Replace("(Clone)", "").Trim();
        MethodInfo method = GetType().GetMethod(
            itemName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
        );
        if(method != null) method.Invoke(this, null);
        else Debug.LogWarning($"Fonction manquante pour {itemName}");


    }

    void OnDestroy()
    {
        UseItem(transform.gameObject.name);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "Player")
        {
            Destroy(transform.gameObject);
        }
    }


    private void TrashItem()
    {
        Controller.TrashCount += 10f;
    }

    
    private void HealthItem(){
        float _healvalue = 10f;
        Controller.healPlayer(_healvalue);
    }


    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, 1, 0) * speed * Time.deltaTime);
    }
}
