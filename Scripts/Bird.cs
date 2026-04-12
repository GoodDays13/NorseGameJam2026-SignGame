using UnityEngine;

public class Bird: MonoBehaviour
{
    public GameObject camera, player;
    private Rigidbody _rbBird;
    [SerializeField] private bool left;
    private bool cameraInView = false;

    public health birdHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rbBird = GetComponent<Rigidbody>();
        Debug.Log(birdHealth.getHealthPoints());
    }

    /*void FixedUpdate()
    {
        collideWithPlayer();
    }*/

    // Update is called once per frame
    void Update()
    {
        cameraInView = cameraPosCheck();
        if (cameraInView)
            MoveBird();
        else
            _rbBird.linearVelocity = new Vector3(0,0,0);
    }

    void MoveBird()
    {
        if (left) //Going left
            _rbBird.linearVelocity = new Vector3(-8,_rbBird.linearVelocity.y,0);
        else
            _rbBird.linearVelocity = new Vector3(8,_rbBird.linearVelocity.y,0);
    }

    bool cameraPosCheck()
    {
        bool result = false;
        float birdX = transform.position.x;
        float cameraX = camera.transform.position.x;

        float XDistance = birdX - cameraX;

        //Absolute value
        if (XDistance < 0) XDistance *= -1;

        if (XDistance < 18)
            result = true;

        return result;
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collided with object");
        _rbBird.linearVelocity = new Vector3((_rbBird.linearVelocity.x * -1),_rbBird.linearVelocity.y,0);
        birdHealth.GetHurt();
    }
}
