using Unity.VisualScripting;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Variables")]
    [SerializeField] private int concussioningObjectLayer;

    [SerializeField] private float concussionSpinRate;

    [SerializeField] private float maxConcussionTime;
    [HideInInspector] public bool concussed;
    private float concussedTime;

    [SerializeField] private float smoothRate;


    private void Update()
    {
        Debug.Log(playerMovement.rigidbody.angularVelocity);

        if(concussed)
            HandleConcussed();
    }

    private void OnCollisionEnter(Collision other)
    {
        //Can't get concussed multiple times in a row
        if (concussed) return;

        if (other.gameObject.layer == concussioningObjectLayer)
        {
            StartConcussion();
        }
    }

    private void StartConcussion()
    {
        concussed = true;
        concussedTime = maxConcussionTime;

        currentSpinRate = concussionSpinRate;

        playerMovement.PreventMovement();
    }

    private float targetYRotation, currentYRotation;
    private float currentSpinRate;

    private void HandleConcussed()
    {
        Vector3 rot = transform.eulerAngles;

        targetYRotation += Time.deltaTime * currentSpinRate;

        currentYRotation = Mathf.Lerp(currentYRotation, targetYRotation, Time.deltaTime * smoothRate);

        rot.y = currentYRotation;

        transform.eulerAngles = rot;

        //Update timer
        concussedTime -= Time.deltaTime;

        currentSpinRate = (concussedTime / maxConcussionTime) * concussionSpinRate;

        Debug.Log(currentSpinRate);

        //Check if time is up
        if (concussedTime <= 0)
            EndConcussion();
    }

    private void EndConcussion()
    {
        concussed = false;

        playerMovement.KeepCameraRotation();

        playerMovement.TryToReenableMovement();
    }

}
