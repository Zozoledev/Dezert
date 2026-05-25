
using UnityEngine;

public class ApplyingDamage : MonoBehaviour
{

    private bool _canReceiveDamage;
    private FollowPlayerNPC  _parentScript;
    private bool _playerIsinTrigger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _canReceiveDamage = true;
        _parentScript = GetComponentInParent<FollowPlayerNPC>();
        _playerIsinTrigger = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(_canReceiveDamage && _playerIsinTrigger){
            Controller.gettingTouch(_parentScript.dmg);
            _canReceiveDamage = false;
            StartCoroutine(ResetReceiveDamage());

        }
    }

    private System.Collections.IEnumerator ResetReceiveDamage()
    {
        yield return new WaitForSeconds(3f); 
        _canReceiveDamage = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "Player"){
            _playerIsinTrigger = true;
        }

    }

    private void OnTriggerExit2D(Collider2D collision){
        if(collision.gameObject.name == "Player"){
            _playerIsinTrigger = false;
        }
    }
}
