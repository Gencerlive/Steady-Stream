using Unity.VisualScripting;
using UnityEngine;

public class SharkSpawner : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private GameObject sharkPrefab;
    private GameObject currentShark;

    [SerializeField] private Transform startingPoint;
    [SerializeField] private Transform endPoint;

    [Header("Variables")]
    [SerializeField] private float gracePeriodTime;
    private float gracePeriodTimer;

    private bool isGracePeriod;

    private bool playerInSpawningBounds;

    // Update is called once per frame
    void Update()
    {
        if (!isGracePeriod && currentShark == null)
            StartGracePeriod();

        if(isGracePeriod && playerInSpawningBounds)
        {
            if (gracePeriodTimer <= 0)
            {
                SpawnShark();
            }
            else
                gracePeriodTimer -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Spawned");

            SpawnShark();

            playerInSpawningBounds = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            DespawnShark();

            playerInSpawningBounds = false;
        }
    }

    private void SpawnShark()
    {
        //If there is a shark in player dont spawn a new one
        if (currentShark != null) return;

        isGracePeriod = false;

        currentShark = Instantiate(sharkPrefab, startingPoint.position, Quaternion.identity);

        SharkAI ai = currentShark.GetComponent<SharkAI>();

        ai.startingPoint = startingPoint;
        ai.endPoint = endPoint;
    }

    private void DespawnShark()
    {
        //Don't a despawn with no shark
        if (currentShark == null) return;

        SharkAI ai = currentShark.GetComponent<SharkAI>();

        ai.DisableChase();
        ai.endPoint = startingPoint;
    }

    private void StartGracePeriod()
    {
        gracePeriodTimer = gracePeriodTime;
        isGracePeriod = true;
    }
}
