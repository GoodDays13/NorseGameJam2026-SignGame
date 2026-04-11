using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public GameObject player;
    private float targetX = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        targetX = player.transform.position.x;

        //if (targetX > 0)
            transform.position = new Vector3(targetX, 1, -10);
    }
}
