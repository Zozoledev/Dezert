using UnityEngine;
using UnityEngine.UIElements;

public class UiTrash : MonoBehaviour
{
    [Header("GET COMPONENT")]
    [SerializeField] private UIDocument _ui;
    [SerializeField] private Label _trashCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnEnable(){
        _ui = GetComponent<UIDocument>();
        var root = _ui.rootVisualElement;

        _trashCount = root.Q<Label>("TrashCount");
    }



    // Update is called once per frame
    void Update()
    {
        _trashCount.text = "" + Controller.TrashCount;
    }
}
