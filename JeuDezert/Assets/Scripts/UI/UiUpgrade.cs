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

    private void upgradeDMGfunct()
    {
        Debug.Log("BUTTON CLICKED");
    }

    private void exitfunct()
    {
        upgradeUIGameObject.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
