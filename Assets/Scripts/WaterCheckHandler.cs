using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WaterCheckHandler : MonoBehaviour
{
    private List<GameObject> currentlyInWater = new List<GameObject>();

    [Header("Components")]
    [SerializeField] private PlayerMovement playerMovement;
    private Rigidbody rigidbody;

    [Header("Variables")]
    [SerializeField] private int waterLayer = 4;

    private void Awake()
    {
        rigidbody = playerMovement.rigidbody;

        rigidbody.useGravity = true;
        playerMovement.isInWater = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == waterLayer)
        {
            currentlyInWater.Add(other.gameObject);

            playerMovement.isInWater = true;

            rigidbody.useGravity = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        currentlyInWater.Remove(other.gameObject);

        if (other.gameObject.layer == waterLayer && currentlyInWater.Count == 0)
        {
            OutOfWater();
        }
    }

    private void OutOfWater()
    {
        playerMovement.isInWater = false;

        rigidbody.useGravity = true;
    }
}
