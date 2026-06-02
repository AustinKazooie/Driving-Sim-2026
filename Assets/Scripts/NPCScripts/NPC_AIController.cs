using UnityEngine;
using System.Collections;

public class NPC_AIController : MonoBehaviour
{
    private NPC_Behavior carBehavior;
    private NPC_Manager manager;

    [Header("Navigation")]
    public Transform currentWaypoint;
    public float waypointReachDistance = 10f;
    public float lookAheadDistance = 20f;

    [Header("Tuning")]
    public float cruiseSpeed = 45f; // MPH
    public float chaseSpeed = 65f;  // MPH

    [Header("Position Check")]
    public float minimumTimePassed;
    public float minimumDistanceTraveled;
    public float timeReversing;

    //Internals
    Coroutine reverseCoroutine;

    void Start()
    {
        carBehavior = GetComponent<NPC_Behavior>();
        manager = carBehavior.mainManager;

        // Pick initial waypoint
        PickNewWaypoint();
    }

    void Update()
    {
        if (currentWaypoint == null)
        {
            PickNewWaypoint();
            return;
        }

        // Check if reached waypoint
        Vector2 carPos = new Vector2(transform.position.x, transform.position.z);
        Vector2 waypointPos = new Vector2(currentWaypoint.position.x, currentWaypoint.position.z);

        float distToWaypoint = Vector2.Distance(carPos, waypointPos);
        if (distToWaypoint < waypointReachDistance)
        {
            PickNewWaypoint();
        }

        // Calculate inputs based on state
        if (carBehavior.aiState == NPC_Behavior.AIState.Roaming)
        {
            RoamingBehavior();
        }
        else
        {
            ChasingBehavior();
        }

        if(reverseCoroutine == null)
        {
            reverseCoroutine = StartCoroutine(PositionCheck(gameObject.transform.position));
        }
    }

    void RoamingBehavior()
    {
        float targetSpeed = cruiseSpeed;
        float currentSpeed = carBehavior.GetSpeedMPH();

        // Steering: aim toward waypoint
        float steering = CalculateSteering(currentWaypoint.position);

        // Throttle: maintain cruise speed
        float throttle = (currentSpeed < targetSpeed) ? 1f : 0f;
        float brake = (currentSpeed > targetSpeed + 5f) ? 0.3f : 0f;

        carBehavior.SetInput(throttle, brake, steering);
    }

    void ChasingBehavior()
    {
        Transform player = carBehavior.playerCarController.transform;
        float targetSpeed = chaseSpeed;
        float currentSpeed = carBehavior.GetSpeedMPH();

        // Steering: aim toward player
        float steering = CalculateSteering(player.position);

        // Throttle: go fast!
        float throttle = (currentSpeed < targetSpeed) ? 1f : 0f;
        float brake = 0f;

        carBehavior.SetInput(throttle, brake, steering);
    }

    float CalculateSteering(Vector3 targetPosition)
    {
        // Direction to target
        Vector3 directionToTarget = (targetPosition - transform.position).normalized;

        // Project onto horizontal plane
        directionToTarget.y = 0;

        // Get angle between forward and target
        float angleToTarget = Vector3.SignedAngle(transform.forward, directionToTarget, Vector3.up);

        // Normalize to -1 to 1
        return Mathf.Clamp(angleToTarget / carBehavior.maxSteerAngle, -1f, 1f);
    }

    void PickNewWaypoint()
    {
        if (manager != null && manager.waypoints.Count > 0)
        {
            Transform newWaypoint;
            do
            {
                newWaypoint = manager.waypoints[Random.Range(0, manager.waypoints.Count)];
            }
            while (newWaypoint == currentWaypoint && manager.waypoints.Count > 1);

            currentWaypoint = newWaypoint;
        }
    }

    IEnumerator PositionCheck(Vector3 pos)
    {
        yield return new WaitForSeconds(minimumTimePassed);
        Vector2 oldPos = new Vector2(pos.x, pos.z);
        Vector2 newPos = new Vector2(transform.position.x, transform.position.z);

        if (Vector2.Distance(oldPos, newPos) < minimumDistanceTraveled)
        {
            carBehavior.drivingState = NPC_Behavior.DrivingState.Reverse;

            yield return new WaitForSeconds(timeReversing);

            carBehavior.drivingState = NPC_Behavior.DrivingState.Drive;
        }

        PickNewWaypoint();
        reverseCoroutine = null;
    }
}