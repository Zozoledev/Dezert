using UnityEngine;
using UnityEngine.UIElements;
public class UiAnimatedBackground : MonoBehaviour
{

    [SerializeField] private Sprite[] _animationFrames;
    [SerializeField] private float _framesPerSecond;

    private VisualElement _backgroundElement;
    private int _currentFrame;
    private float _timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnEnable(){
        var uiDocument = GetComponent<UIDocument>();
        if(uiDocument != null){
            _backgroundElement = uiDocument.rootVisualElement.Q<VisualElement>("Background");
        }
    }

    // Update is called once per frame
    void Update()
    {
        _timer += Time.deltaTime;

        if(_timer >= 1f/ _framesPerSecond)
        {
            _timer -= 1f / _framesPerSecond;
            _currentFrame = (_currentFrame + 1) % _animationFrames.Length;
            _backgroundElement.style.backgroundImage = new StyleBackground(_animationFrames[_currentFrame]);
        }
    }
}
