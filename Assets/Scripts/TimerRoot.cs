using UnityEngine;

public class TimerRoot : MonoBehaviour
{
    private float seconds = 0;
    private float milliSeconds = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        milliSeconds += Time.deltaTime; //Get the millisecond count based on the framerate

        if (milliSeconds > 1f)
        {
            seconds += milliSeconds;
            milliSeconds = 0;
        }

        Debug.Log(seconds);
    }
}
