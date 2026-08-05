
using UnityEngine;

public class ApplyingDamage : MonoBehaviour
{

    private bool _canReceiveDamage;
    private FollowPlayerNPC  _parentScript;
    private bool _playerIsinTrigger;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        _parentScript = GetComponentInParent<FollowPlayerNPC>();
        _playerIsinTrigger = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(_playerIsinTrigger && _parentScript.CanAttack){
            _parentScript.ApplyingDMG = true;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "Player"){
            _playerIsinTrigger = true;
        }

        

        //Debug.Log("AT NPC" + collision.gameObject.name);

    }

    private void OnTriggerExit2D(Collider2D collision){
        if(collision.gameObject.name == "Player"){
            _playerIsinTrigger = false;
        }

        

    }
}
