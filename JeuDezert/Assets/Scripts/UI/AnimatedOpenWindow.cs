using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class AnimatedOpenWindow : MonoBehaviour
{
    [Header("Get component")]
    [SerializeField] private UIDocument Ui;
    [SerializeField] private List<VisualElement> allWindow;
    [SerializeField] private float origin = 1f;
    [SerializeField] private float numberStep;
    private float step => origin / numberStep;
    void Start()
    {
        
    }


    void OnEnable(){
        if (Ui == null){
            Ui = GetComponent<UIDocument>();
        }
        
        allWindow = Ui.rootVisualElement.Query<VisualElement>(className : "OpenWindow").ToList(); 

        if(allWindow != null){
            foreach(var window in allWindow){
                window.style.scale = new StyleScale(new Vector3(1f, 0f, 1f));
            }
     
        }

        var clickableWindows = Ui.rootVisualElement.Query<VisualElement>(className: "window").ToList();
        foreach (var window in clickableWindows)
        {
            window.RegisterCallback<PointerDownEvent>(_ => window.AddToClassList("window--active"));
            window.RegisterCallback<PointerUpEvent>(_ => window.RemoveFromClassList("window--active"));
            window.RegisterCallback<PointerLeaveEvent>(_ => window.RemoveFromClassList("window--active"));
            window.RegisterCallback<PointerCaptureOutEvent>(_ => window.RemoveFromClassList("window--active"));
        }

    }

  

    void Update(){
        foreach(var window in allWindow){
            Vector3 resolvedScale = window.resolvedStyle.scale.value;
            if(resolvedScale.y < origin){
                //Debug.Log("" + resolvedScale.y);
                window.style.scale = new StyleScale(new Vector3(1f, resolvedScale.y + step, 1f)) ;
                //Debug.Log("" + resolvedScale.y);

            }
            
        }
        
    
    }
}
