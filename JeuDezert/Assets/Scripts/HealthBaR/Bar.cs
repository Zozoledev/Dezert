using System;
using System.Collections;
using UnityEngine;
using RectTransformExtensions;


public class Bar : MonoBehaviour
{
    [field:SerializeField]
    public int MaxValue { get; set;}
    [field:SerializeField]
    public int Value {get; set;}
    [field:SerializeField]
    private RectTransform _topBar;
    [field:SerializeField]
    private RectTransform _bottomBar;
    [field:SerializeField]
    private float _speed;

    private float _fullWidth;
    private float TargetWidth => Value * _fullWidth / MaxValue;

    private Coroutine _adjustBarWidthCoroutine;

    void Start()
    {
        _fullWidth = _topBar.rect.width;
        FollowPlayerNPC attribute = GetComponentInParent<FollowPlayerNPC>();
        MaxValue = (int)attribute.life;
        Value = MaxValue;

    }
    public void Change(int amount)
    {
        Value = Math.Clamp(Value + amount, 0, MaxValue);
        if(_adjustBarWidthCoroutine != null)
        {
            StopCoroutine(_adjustBarWidthCoroutine);
        }
        _adjustBarWidthCoroutine = StartCoroutine(AdjustBarWidth(amount));  
    }

    void Update()
    {
        
    }

    private IEnumerator AdjustBarWidth(int amount){
        var suddenChangeBar = amount >= 0 ? _bottomBar : _topBar;
        var slowChangeBar = amount >= 0 ? _topBar : _bottomBar; 
        suddenChangeBar.SetWidth(TargetWidth);
        while(Math.Abs(suddenChangeBar.rect.width - slowChangeBar.rect.width) > 1f){
            slowChangeBar.SetWidth(Mathf.Lerp(slowChangeBar.rect.width, TargetWidth, Time.deltaTime * _speed ));
            yield return null; 
        }
        slowChangeBar.SetWidth(TargetWidth);
    }
}
