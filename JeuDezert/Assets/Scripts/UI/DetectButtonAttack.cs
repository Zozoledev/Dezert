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
        attackbutton.RegisterCallback<PointerUpEvent>(ReleaseButton);



        
    }

    void OnDisable()
    {
        attackbutton.clicked -= PressButton;
    }

    void PressButton()
    {
    
        Debug.Log("YOU ARE PRESSING BUTTON + " + i);
        i++;
        Controller.pressAttack = true;
    }


    void ReleaseButton(PointerUpEvent evt)
    {
        
        Controller.pressAttack = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
