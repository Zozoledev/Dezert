using UnityEngine;
using UnityEngine.UI;

public class DayController : MonoBehaviour
{

    public float night_duration = 20f;
    public float day_duration = 30f;

    public static bool IsItDay;

    
    [SerializeField] private float timer = 0f;

    /* Animation passage à la nuit*/
    public GameObject Camera;
    public GameObject CanvaCameraNightAnimation;
    public GameObject GONightFilter;
    public RawImage RI_NightFIlter;

    /* Ratio pour passer de jour à nuit avec une animation smooth*/
    private float max_value_opacity = 160f;
    private float ratio_day_time => max_value_opacity / day_duration;
    private float ratio_night_time => max_value_opacity / night_duration;
    private float opacity = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsItDay = true;

        /* Animation passage à la nuit*/
        Camera = GameObject.Find("Camera");
        CanvaCameraNightAnimation = Camera.transform.GetChild(0).gameObject;
        GONightFilter = CanvaCameraNightAnimation.transform.GetChild(0).gameObject;
        RI_NightFIlter = GONightFilter.GetComponent<RawImage>();
         
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(IsItDay && timer>=day_duration){
            IsItDay = !IsItDay;
            timer = 0f;
            
            
        }
        if(!IsItDay && timer >= night_duration){
            IsItDay = !IsItDay;
            timer = 0f;

            opacity -= ratio_night_time;
        }
        if(IsItDay){
            var t = Mathf.Clamp01(timer / day_duration);
            opacity = Mathf.Lerp(0, max_value_opacity, t);

        }else{
            var t = Mathf.Clamp01(timer / night_duration);
            opacity = Mathf.Lerp(max_value_opacity, 0, t);

        }
        RI_NightFIlter.color = new Color(0f, 0f, 0f, opacity/255f);

        Debug.Log("TEST WITH OPACITY : " + opacity);

       


        
    }
}
