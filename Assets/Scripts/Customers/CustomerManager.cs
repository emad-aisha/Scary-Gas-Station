using UnityEngine;

public class CustomerManager : MonoBehaviour {

    [Header("Customer")]
    [SerializeField] GameObject TheCustomer;
    [SerializeField] float CustomerSpawnTimer = 2f;

    [Header("MICS")]
    [SerializeField] GameObject Spawner;


    float SpawnTimer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

        SpawnCustomer(true);
        RestCustomerSpawnTimer();
    }

    // Update is called once per frame
    void Update() {

        StartSpawnTimer();

        SpawnCustomer(SpawnTimer <= 0);
    }

    //method to start the SpawnTimer when something happens like the gate being open
    void StartSpawnTimer() {
        //if the customer did not leave
        if (TheCustomer.GetComponent<Customer>().IsCustomerLeaving() == false) {
            return;
        }

        //if the doors is closed
        //return

        SpawnTimer -= Time.deltaTime;
        //Debug.Log("The customer left the player");
    }


    //method to start the spawner when something happens like the gate being open
    void SpawnCustomer(bool startSpawn) {

        if (startSpawn) {
            //spawn the customer into the game
            Instantiate(TheCustomer, Spawner.transform.position + new Vector3(0, 6, 0), Spawner.transform.rotation);
            RestCustomerSpawnTimer();
        }
    }


    //method to reset the CustomerSpawnRate 
    void RestCustomerSpawnTimer() {
        SpawnTimer = CustomerSpawnTimer;
    }

}
