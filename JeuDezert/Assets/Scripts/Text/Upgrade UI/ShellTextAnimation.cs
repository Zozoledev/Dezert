using UnityEngine;
using UnityEngine.UIElements;

public class ShellTextAnimation : MonoBehaviour
{
    /*

                TEXTE SUR LE SHELL DANS MENU UPGRADE
    */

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
    private float _ration_content_shell = 25f / 2048f;

    [Header("Scroller")]
    [SerializeField] private ScrollView _scroll_view;

    [Header("Ligne d'écriture")]
    [SerializeField] private float _second = 0f; 
    [SerializeField] private bool _isuse = false;
    [SerializeField] private string _write_thing = "";
    [SerializeField] private bool _write_in_progress = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnEnable(){

        uiDocument = GetComponent<UIDocument>();

        var root = uiDocument.rootVisualElement;

        _title_shell = root.Q<Label>("Titre_Shell");
        _background = root.Q<VisualElement>("Background");

        //Contenu du shell
        commandes_parts = root.Q<Label>("commands");
        user_info = root.Q<Label>("user_info");



        _background.RegisterCallback<GeometryChangedEvent>(evt => {
            float newWidth = evt.newRect.width;
            _title_shell.style.fontSize = _ratio * newWidth;
            commandes_parts.style.fontSize = _ration_content_shell * newWidth;
            user_info.style.fontSize = _ration_content_shell * newWidth;
        });

        _scroll_view = root.Q<ScrollView>("scroll_principal");
        
        user_info.style.color = new StyleColor(new Color(0.08f, 0.91f, 0.31f));
        user_info.text = "dezerter@dezerter :";
        commandes_parts.text = "";
        _write_thing = "";

        _isuse = false;
        _write_in_progress = false;

        

        
    }

    private System.Collections.IEnumerator WriteAnimation(){
        foreach(var character in _write_thing){
            commandes_parts.text += character;
            yield return new WaitForSeconds(0.01f);
        }
        _write_in_progress = false;
        _write_thing = "";
    }

    // Update is called once per frame
    void Update(){
        _scroll_view.schedule.Execute(() =>{
            _scroll_view.ScrollTo(_scroll_view.contentContainer.ElementAt(_scroll_view.contentContainer.childCount - 1));
        });
        _second += Time.deltaTime;

        if(_write_thing == ""){

            if(_second >= 1f){
                if(!_isuse){
                    commandes_parts.text += "|";
                    _isuse = true;
                }                
            }
            if(_second >= 2f){
                commandes_parts.text = commandes_parts.text.Replace("|", "");
                _second = 0f;
                _isuse = false;
            }

        }else{
            if(!_write_in_progress){
                StartCoroutine(WriteAnimation());
            }
            _write_in_progress = true;
        }
        




    }
}
