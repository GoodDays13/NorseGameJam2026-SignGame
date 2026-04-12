using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class HUDDisplay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TimerRoot getTime;
    public TMP_Text timerDisp;
    public TMP_Text tempHitPointDisp;
    //public GameObject healthBar;
    [SerializeField] private int UIState = 0; //0 = time, 1 = health
    [SerializeField] private health playerHealth;
    void Start()
    {
        timerDisp = GetComponent<TextMeshProUGUI>();
        tempHitPointDisp = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (UIState == 1)
            DrawHealth();
        else
            DrawTime();
    }

    void DrawTime()
    {
        string output;

        if (getTime.getSeconds() > 9)
        {
            output = (getTime.getMinutes()).ToString() + ":";
        }
        else
        {
            output = (getTime.getMinutes()).ToString() + ":0";
        }
        output += (getTime.getSeconds()).ToString() + "." + (getTime.getMilliseconds()).ToString();

        timerDisp.text = output;
    }

    void DrawHealth()
    {
        tempHitPointDisp.text = (playerHealth.getHealthPoints()).ToString();
    }
}
