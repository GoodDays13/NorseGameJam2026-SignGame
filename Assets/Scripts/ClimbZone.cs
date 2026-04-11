using System;
using UnityEngine;

public class ClimbZone : MonoBehaviour
{
    void OnCollisionEnter(Collider other)
    {
        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        if (player != null)
            player.SetClimbZone(this);
    }

    private void OnCollisionExit(Collision collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
            player.SetClimbZone(null);
    }
}
