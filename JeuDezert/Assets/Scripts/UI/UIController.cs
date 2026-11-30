using UnityEngine;

public class UIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject[] cursor;
    [SerializeField] private GameObject menuUpgrade;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (menuUpgrade.activeSelf)
        {
            foreach(var gameobject in cursor){
                gameobject.SetActive(false);
            }
        }
        else
        {
            foreach(var gameobject in cursor){
                gameobject.SetActive(true);
            }
        }
        
    }
}
