using UnityEngine;
//get the HUD class;

public class health : MonoBehaviour
{
    int healthPoints;
    void Start()
    {
        healthPoints = 3;
    }
    void GetHurt()
    {
        healthPoints = healthPoints - 1;
        //placeholder function: update health HUD
        if (healthPoints == 0) { 
            //placeholder function: death function here
        }
    }
    void Restart()
    {
        //reset hp
        healthPoints = 3;
    }
}
