using UnityEngine;
using UnityEngine.UIElements;

public class TextScalable : MonoBehaviour
{

    //METTRE SUR UI BUILDER LA TAILLE DE LECRAN EN 2048 * 768
    [SerializeField] private UIDocument uiDocument;

    [Header("Background")]
    private VisualElement _background; // pour obtenir la nouvelle taille a chaque changement

    [Header("Titre shell")]
    [SerializeField] private Label _title_shell;
    [SerializeField] private float _ratio = 37f / 2048f;  //taille texte / taille ecran

    [Header("Contenu du shell")]
    [SerializeField] private Label commandes_parts;
    [SerializeField] private Label user_info;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnEnable(){

        uiDocument = GetComponent<UIDocument>();

        var root = uiDocument.rootVisualElement;

        _title_shell = root.Q<Label>("Titre_Shell");
        _background = root.Q<VisualElement>("Background");

        _background.RegisterCallback<GeometryChangedEvent>(evt => {
            float newWidth = evt.newRect.width;
            _title_shell.style.fontSize = _ratio * newWidth;
        });
        
        commandes_parts = root.Q<Label>("commands");
        user_info = root.Q<Label>("user_info");
        user_info.style.color = new StyleColor(new Color(0.08f, 0.91f, 0.31f));
        user_info.text = "dezerter@dezerter :";
        commandes_parts.text = "";

    }

    // Update is called once per frame
    void Update()
    {
        var second = 0f;
        bool its_use = false;
        second += Time.deltaTime;
        if(second > 2){
            if(!its_use){
                commandes_parts.text += "|";
                its_use = true;

            }
            if(second > 4){
                second = 0;
                its_use = false;
            }
            

        }else{
            commandes_parts.text = "";
        }

    }
}
