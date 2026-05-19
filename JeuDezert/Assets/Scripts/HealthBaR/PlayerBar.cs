using UnityEngine;
using UnityEngine.UIElements;

public class PlayerBar : MonoBehaviour
{

    private VisualElement _healthbar;


    private float _width => Controller.health * 100f / Controller.maxHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _healthbar.style.width = Length.Percent(_width);
    }

    private void OnEnable()
    {
        UIDocument healthBarUi = GetComponent<UIDocument>();
        var root = healthBarUi.rootVisualElement;
        _healthbar = root.Q<VisualElement>("HealthBarFill");
        
    }


}
