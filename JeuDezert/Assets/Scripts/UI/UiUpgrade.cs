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
    [SerializeField] private Label _damage_information;
    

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

        var scalableLabels = root.Query<Label>().Class("scalable").ToList();

        foreach(var label in scalableLabels){
            label.parent?.RegisterCallback<GeometryChangedEvent>(evt => {
                float parentWidth =evt.newRect.width;
                label.style.fontSize = parentWidth * 0.05f;
            });     
        }

        _damage_information = root.Q<Label>("Damage_Information");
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
      
    }
    // Update is called once per frame
    void Update()
    {
      _damage_information.text = "" + Controller.damage + " dmg.";
 
    }
}
