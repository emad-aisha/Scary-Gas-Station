using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;


public class EntityAI : MonoBehaviour {
    private enum State { Route, Pause, Flee }

    [SerializeField] private string targetTag;
    [SerializeField] private float waitDuration;
    [SerializeField] private float retreatInterval = 0.75f;


    private Transform target;
    private CoverRoute coverRoute;
    private int currentStage;
    private State state = State.Route;
    private float waitTimer;
    private float retreatTimer;

    private void Start() {
        GameObject targetObject = FindWithTag(targetTag);
        if (targetObject == null) {
            enabled = false;
            return;
        }

        if (coverRoute == null) {
            Debug.LogWarning("EntityAI on " + gameObject.name + " has no route. It needs to be spawned with SetRoute.");
            enabled = false;
            return;
        }

        target = targetObject.transform;
        waitTimer = waitDuration;
        retreatTimer = retreatInterval;
    }
    // Update is called once per frame
    private void Update() {
        switch (state) {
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

    private void UpdateRoute() {
        if (IsFloodLightOn()) {
            UpdateRetreat();
            return;
        }
        retreatTimer = retreatInterval;

        if (waitTimer > 0f) {
            waitTimer -= Time.deltaTime;
            return;
        }
        

        if (currentStage < coverRoute.Count) {
            Teleport(coverRoute.GetPoint(currentStage));
            currentStage++;
            waitTimer = waitDuration;
            return;
        }

        Teleport(target);
        waitTimer = waitDuration;
        state = State.Pause;
    }

    private void UpdatePause() {
        if (waitTimer > 0f) {
            waitTimer -= Time.deltaTime;
            return;
        }
        state = State.Flee;
    }

    private void UpdateFlee() {
        if (NightManager.instance != null) {
            NightManager.instance.LoseNight();
        }

        Destroy(gameObject);
    }



    private GameObject FindWithTag(string tagName) {
        if (string.IsNullOrEmpty(tagName)) {
            Debug.LogWarning("A tag field is not set for EntityAI on " + gameObject.name);
            return null;
        }

        GameObject found = GameObject.FindGameObjectWithTag(tagName);
        if (found == null) {
            Debug.LogWarning("No GameObject found with tag " + tagName + " for EntityAI on " + gameObject.name);
        }

        return found;
    }

    public void SetRoute(CoverRoute route) {
        coverRoute = route;
    }

    private void Teleport(Transform point) {
        transform.position = new Vector3(point.position.x, transform.position.y, point.position.z);
    }

    private bool IsFloodLightOn() 
    {
        Floodlight floodlight = coverRoute.FloodlightRoute;
        return floodlight != null && floodlight.IsOn;
    }

    private void UpdateRetreat() {
        retreatTimer -= Time.deltaTime;
        if (retreatTimer > 0) {
            return;
        }

        retreatTimer = retreatInterval;
        waitTimer = waitDuration;
        currentStage--;

        if (currentStage <= 0) {
            Destroy(gameObject);
            return;
        }

        Teleport(coverRoute.GetPoint(currentStage - 1));
    }
}




