using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class DetectButtonAttack : MonoBehaviour
{
    [Header("GET COMPONENT")]
    [SerializeField] private UIDocument uidocumentButton;
    [SerializeField] private Button attackbutton;
  

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
    }

    void OnEnable()
    {
        // Cherche le UIDocument depuis la racine (un parent qui ne se désactive pas)
        if (uidocumentButton == null) { 
            uidocumentButton = GetComponentInParent<UIDocument>();
        }
        
        if (uidocumentButton == null)
        {
            Debug.LogError("UIDocument pas trouvé!");
            return;
        }

        var root = uidocumentButton.rootVisualElement;
        if (root == null)
        {
            Debug.LogError("rootVisualElement est null!");
            return;
        }
        
        attackbutton = root.Q<Button>("ATTACK");
        
        Debug.Log($"OnEnable - attackbutton trouvé: {attackbutton != null}");
        
        if (attackbutton != null)
        {
            attackbutton.RegisterCallback<ClickEvent>(OnAttackButtonClick);
            Debug.Log("Callback enregistré avec RegisterCallback");
        }
        else
        {
            Debug.LogError("ERREUR: Bouton ATTACK pas trouvé!");
        }
        
        // Réinitialise l'état du contrôleur en cas de réactivation
        Controller.pressAttack = false;
    }
        



        
    

    void OnDisable()
    {
        if (attackbutton != null)
        {
            attackbutton.UnregisterCallback<ClickEvent>(OnAttackButtonClick);
        }
        StopCoroutine(nameof(ResetAttackAfterAnimation));
        Controller.pressAttack = false;
    }

    void OnAttackButtonClick(ClickEvent evt)
    {
        Debug.Log("OUI ON ATTACK BUTTON CLICK FIRST FUNCTUION");
        PressButton();
    }

    void PressButton()
    {
        Debug.Log("PressButton appelé!");
        Debug.Log($"pressAttack actuellement: {Controller.pressAttack}");
        
        if (!Controller.pressAttack) // Évite de relancer si déjà en attaque
        {
            Debug.Log("Lancement de l'attaque!");
            Controller.pressAttack = true;
            StartCoroutine(nameof(ResetAttackAfterAnimation));
        }
        else
        {
            Debug.LogWarning("Attaque bloquée car pressAttack = true");
        }
    }

    private System.Collections.IEnumerator ResetAttackAfterAnimation()
    {
        
        
        yield return new WaitForSeconds(0.5f); 
        Controller.pressAttack = false;
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
