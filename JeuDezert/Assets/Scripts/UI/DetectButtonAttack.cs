using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class DetectButtonAttack : MonoBehaviour
{
    [Header("GET COMPONENT")]
    [SerializeField] private UIDocument uidocumentButton;
    [SerializeField] private Button attackbutton;
    private int i = 0;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
    }

    void OnEnable()
    {
        if (uidocumentButton == null) { 
            uidocumentButton = GetComponent<UIDocument>();
        }

        var root = uidocumentButton.rootVisualElement;
        attackbutton = root.Q<Button>("ATTACK");
        attackbutton.clicked += PressButton;
        



        
    }

    void OnDisable()
    {
        attackbutton.clicked -= PressButton;
    }

    void PressButton()
    {
    
        Debug.Log("YOU ARE PRESSING BUTTON + " + i);
        i++;
        if (!Controller.pressAttack) // Évite de relancer si déjà en attaque
        {
            Controller.pressAttack = true;
            StartCoroutine(ResetAttackAfterAnimation());
        }
    }

    private System.Collections.IEnumerator ResetAttackAfterAnimation()
    {
        // Attendre la durée de l'animation (remplacez 1f par la durée réelle de votre animation)
        
        yield return new WaitForSeconds(0.5f); // Ajustez selon la longueur de l'animation
        Controller.pressAttack = false;
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
