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
    [SerializeField] private Label _nex_upgrade_damge;
    
    [Header("Equilibrage")]
    //coin upgrade degats
    [SerializeField] private int _lvl_dmg_upgrade;
    private float count_trash => _lvl_dmg_upgrade * 20f;
    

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

        _lvl_dmg_upgrade = 1;

        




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
        _nex_upgrade_damge = root.Q<Label>("Next_upgrade_dmg");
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
        if(Controller.TrashCount >= count_trash){
            Controller.TrashCount -= count_trash;
            Controller.damage *= 1.50f;
            _lvl_dmg_upgrade++;

        }
    }

    public void exitfunct()
    {
        upgradeUIGameObject.SetActive(false);
      
    }
    // Update is called once per frame
    void Update()
    {
      _damage_information.text = "" + (int)Controller.damage + " de degats";
      var count_next_dmg = (int) Controller.damage * 1.50f -  Controller.damage;
      _nex_upgrade_damge.text = "-" + count_trash + " trash pour +" + count_next_dmg + " de degats" ;
 
    }
}
