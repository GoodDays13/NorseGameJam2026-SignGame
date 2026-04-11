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
            Die()
        }
    }
    void Restart()
    {
        //reset hp
        healthPoints = 3;
    }
    void Die()
    {
        //replace with line to turn on the death HUD
    }
}
