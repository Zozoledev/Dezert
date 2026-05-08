using UnityEngine;
using UnityEngine.UIElements;

public class UiUpgrade : MonoBehaviour
{
    [Header("GET COMPONENT")]
    [SerializeField] private UIDocument upgradeUI;
    [SerializeField] private GameObject upgradeUIGameObject;
    [SerializeField] private Button upgradeDMG;
    [SerializeField] private Button upgradeHLT;
    [SerializeField] private Button exit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upgradeUI = GetComponent<UIDocument>();
        var root = upgradeUI.rootVisualElement;

        upgradeDMG = root.Q<Button>("DamageUpgrade");
        upgradeHLT = root.Q<Button>("DamageHealth");
        exit = root.Q<Button>("Exit");

        upgradeDMG.clicked += upgradeDMGfunct;
        exit.clicked += exitfunct;




    }

    private void OnEnable()
    {
        if (upgradeUI == null) { 
            upgradeUI = GetComponent<UIDocument>();
        }

        var root = upgradeUI.rootVisualElement;
        
        upgradeDMG = root.Q<Button>("DamageUpgrade");
        exit = root.Q<Button>("Exit");

        if (upgradeUI != null)
        {
            upgradeDMG.clicked += upgradeDMGfunct;
        }

        if (exit != null)
        {
            exit.clicked += exitfunct;
        }
       
    }

    private void OnDisable()
    {
        if (upgradeUI != null)
        {
            upgradeDMG.clicked -= upgradeDMGfunct;
        }

        if (exit != null)
        {
            exit.clicked -= exitfunct;
        }
    }

    private void upgradeDMGfunct()
    {
        Debug.Log("BUTTON CLICKED");
    }

    public void exitfunct()
    {
        upgradeUIGameObject.SetActive(false);
        Controller.canMove = true;
        //JoystickController.input = Vector3.zero;
    }
    // Update is called once per frame
    void Update()
    {
      

    }
}
