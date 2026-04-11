using UnityEngine;

public class LedgeReact : MonoBehaviour
{
    public int difficultyState = 1; //So the timer can vary between different difficulty levels
    private int timer = 0;
    private int seconds = 0;
    private float milliseconds = 0f;

    private int state = 0; //Enum might be better down the road for this but at this point whatever
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = GetTimerAmount();
    }

    // Update is called once per frame
    void Update()
    {
        milliseconds += Time.deltaTime;

        if (milliseconds > 1)
        {
            seconds = (int)milliseconds;
            milliseconds = 0;
        }
    }

    int GetTimerAmount()
    {
        int timeAmount = 1;
        switch (difficultyState)
        {
            case 1:
                timeAmount = 5;
            break;

            case 2:
                timeAmount = 3;
            break;
        }

        return timeAmount;
    }

    bool EndState()
    {
        bool result;

        if (seconds == timer)
            result = true;
        else
            result = false;

        return result;
    }


}
