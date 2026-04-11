using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public GameObject player;
    private float targetX = 0;
    private float targetY = 0;
    [SerializeField] private float targetZ = -10; //Determines how close the camera is, since this is a 2D game
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        targetX = player.transform.position.x;
        targetY = player.transform.position.y;

        if (targetY > 1)
            transform.position = new Vector3(targetX, targetY, targetZ);
        else
            transform.position = new Vector3(targetX, 1, targetZ);
    }
}
