using System.Collections;
using UnityEngine;


public class EntityAI : MonoBehaviour
{
    private enum State { Route, Pause, Flee }

    [SerializeField] private string targetTag;
    [SerializeField] private float chaseSpeed;
    [SerializeField] private float stopDistance;
    [SerializeField] private float waitDuration;
    [SerializeField] private float fleeSpeed;

    private Transform target;
    private CoverRoute coverRoute;
    private int currentStage;
    private State state = State.Route;
    private Transform despawnPoint;
    private float waitTimer;

    private void Start()
    {
        GameObject targetObject = FindWithTag(targetTag);
        if (targetObject == null)
        {
            enabled = false;
            return;
        }

        if (coverRoute == null || despawnPoint == null)
        {
            Debug.LogWarning("EntityAI on " + gameObject.name + " has no route or despawn point. It needs to be spawned with SetRoute.");
            enabled = false;
            return;
        }

        target = targetObject.transform;
    }
    // Update is called once per frame
    private void Update()
    {
        switch (state)
        {
            case State.Route:
                UpdateRoute();
                break;
            case State.Pause:
                UpdatePause();
                break;
            case State.Flee:
                UpdateFlee();
                break;
        }
    }

    private void UpdateRoute()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        if (currentStage < coverRoute.Count)
        {
            if (MoveToward(coverRoute.GetPoint(currentStage).position, chaseSpeed))
            {
                currentStage++;
                waitTimer = waitDuration;
            }
            return;
        }

        if (MoveToward(target.position, chaseSpeed))
        {
            waitTimer = waitDuration;
            state = State.Pause;
        }
    }

    private void UpdatePause()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }
        state = State.Flee;
    }

    private void UpdateFlee()
    {
        if (MoveToward(despawnPoint.position, fleeSpeed))
        {
            Destroy(gameObject);
        }
    }

    private bool MoveToward(Vector3 destination, float speed)
    {
        Vector3 goal = new Vector3(destination.x, transform.position.y, destination.z);
        if (Vector3.Distance(transform.position, goal) <= stopDistance)
        {
            return true;
        }

        transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);
        return false;
    }

    private GameObject FindWithTag(string tagName)
    {
        if (string.IsNullOrEmpty(tagName))
        {
            Debug.LogWarning("A tag field is not set for EntityAI on " + gameObject.name);
            return null;
        }

        GameObject found = GameObject.FindGameObjectWithTag(tagName);
        if (found == null)
        {
            Debug.LogWarning("No GameObject found with tag " + tagName + " for EntityAI on " + gameObject.name);
        }

        return found;
    }

    public void SetRoute(CoverRoute route)
    {
        coverRoute = route;
        despawnPoint = route.DespawnPoint;
    }
}


