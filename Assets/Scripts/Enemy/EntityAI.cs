using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;


public class EntityAI : MonoBehaviour 
{
    private enum State { Route, Pause, Flee }

    [SerializeField] private string targetTag;
    [SerializeField] private float waitDuration;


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
        waitTimer = waitDuration;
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
            Teleport(coverRoute.GetPoint(currentStage));
            currentStage++;
            waitTimer = waitDuration;
            return;
        }

        Teleport(target);
        waitTimer = waitDuration;
        state = State.Pause;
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
        Destroy(gameObject);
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

    private void Teleport(Transform point) 
    { 
        transform.position = new Vector3(point.position.x, transform.position.y, point.position.z);
    }
}




