using UnityEngine;

public class MovingObstacle: MonoBehaviour
{
    public GameObject camera;
    private Rigidbody _rbBird;
    //[SerializeField] private Rigidbody player;
    [SerializeField] private bool left;
    private bool cameraInView = false;

    public health playerHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rbBird = GetComponent<Rigidbody>();
    }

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
        if (collision.gameObject.CompareTag("Player"))
        {
            playerHealth.GetHurt();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("ReversePoint"))
        {
            left = !left;
        }
    }
}
