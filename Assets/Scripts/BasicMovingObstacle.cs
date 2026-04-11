using UnityEngine;

public class BasicMovingObstacle : MonoBehaviour
{
    /*
        PLACEHOLDER PLACEHOLDER

        This is mostly just to have something but this could easily change, take this as reference
    */
    private Rigidbody _rbOb;
    [SerializeField] private bool left;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rbOb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (left) //Going left
            _rbOb.linearVelocity = new Vector3(-8,_rbOb.linearVelocity.y,0);
        else
            _rbOb.linearVelocity = new Vector3(8,_rbOb.linearVelocity.y,0);
    }
}
