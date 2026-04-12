using UnityEngine;

public class TimerRoot : MonoBehaviour
{
    private int seconds = 0;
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
            seconds += (int)milliSeconds;
            milliSeconds = 0;
        }
    }

    public int getSeconds()
    {
        return seconds % 60;
    }

    public int getMinutes()
    {
        return seconds / 60;
    }

    public int getMilliseconds()
    {
        return (int)(milliSeconds * 100);
    }
}
