using System;
using UnityEngine;

public class ClimbZone : MonoBehaviour
{
    [SerializeField] public Transform destination;
    [SerializeField] public Vector2 margin;
    [SerializeField] public bool left;
    
    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        if (player != null)
            player.SetClimbZone(this);
    }

    private void OnTriggerExit(Collider collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
            player.SetClimbZone(null);
    }
}
