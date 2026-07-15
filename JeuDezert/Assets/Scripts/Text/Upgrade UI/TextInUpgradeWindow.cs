using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic; 

public class TextInUpgradeWindow : MonoBehaviour
{

    [Header("GET COMPONENT")]
    [SerializeField] private UIDocument Ui;

    [Header("Ratio Text For All Window Size")]
    [SerializeField] private float RatioTitle = 50f / 2048f;
    [SerializeField] private float RatioInformation = 30f / 2048f;
    [SerializeField] private float RatioDynamicalText = 25f / 2048f;

    [Header("Liste avec tous les textes")]
    [SerializeField] private List<Label> UpgradeTitle;
    [SerializeField] private List<Label> UpgradeInformation;
    [SerializeField] private List<Label> UpgradeDynamicalText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable(){
        if(Ui == null){
            Ui = GetComponent<UIDocument>();
        }

        var background = Ui.rootVisualElement.Q<VisualElement>("Background");

        //Obtenir tous les texte en fonction de leur nom de class
        var root = Ui.rootVisualElement;
        UpgradeTitle = root.Query<Label>(className : "titleUpgrade").ToList();
        UpgradeInformation = root.Query<Label>(className : "informationUpgrade").ToList();
        UpgradeDynamicalText = root.Query<Label>(className : "dynamicalUpgrade").ToList();

        background.RegisterCallback<GeometryChangedEvent>(evt =>{
            float newWidth = evt.newRect.width;
            foreach(var txt in UpgradeTitle){
                txt.style.fontSize = RatioTitle * newWidth;
            }

            foreach(var txt in UpgradeInformation){
                txt.style.fontSize = RatioInformation * newWidth;
            }

            foreach(var txt in UpgradeDynamicalText){
                txt.style.fontSize = RatioDynamicalText * newWidth;
            }
        });
    }
}
