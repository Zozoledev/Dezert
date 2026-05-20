
using UnityEngine;

public class ApplyingDamage : MonoBehaviour
{

    private bool _canReceiveDamage;
    private FollowPlayerNPC  _parentScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _canReceiveDamage = true;
        _parentScript = GetComponentInParent<FollowPlayerNPC>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!_canReceiveDamage)
        {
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
        if (_canReceiveDamage && collision.gameObject.name == "Player")
        {
            Controller.gettingTouch(_parentScript.dmg);
            _canReceiveDamage = false;
            StartCoroutine(ResetReceiveDamage());
        }
    }
}
