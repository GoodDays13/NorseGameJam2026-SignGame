using UnityEngine;
using UnityEngine.SceneManagement;

public class health : MonoBehaviour
{
    int healthPoints;
    void Start()
    {
        healthPoints = 3;
    }
    public void GetHurt()
    {
        healthPoints = healthPoints - 1;
        //placeholder function: update health HUD
        if (healthPoints == 0) { 
            Die();
        }
    }
    public int getHealthPoints()
    {
        return healthPoints;
    }
    public void Restart()
    {
        //reset hp
        healthPoints = 3;
    }
    public void Die()
    {
        //replace with line to turn on the death HUD
        SceneManager.LoadScene("GameOver", LoadSceneMode.Single);
    }
}
