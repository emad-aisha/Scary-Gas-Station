using System.Collections;
using UnityEngine;

public class Customer : MonoBehaviour, IClickReaction {
    [Header("Characterist")]
    [SerializeField] float MaxPatienceTimer = 3f;
    [SerializeField] int GreedValue = 1;
    [SerializeField] int OrderGasChance = 50;

    float CurrentPatienceTimer;//Meter
    int OrderChance;

    //[Header("Sounds/FX")]
    //[SerializeField] AudioClip CustomerWaiting;
    //[SerializeField] AudioClip CustomerIsLosingPatience;
    //[SerializeField] AudioClip CustomerIsTalking;
    //[SerializeField] AudioClip CustomerIsWalking;
    //[SerializeField] AudioClip CustomerLeftMoney;

    [Header("Debug")]
    [SerializeField] bool IsBlackOut = false;
    [SerializeField] bool IsInteracting = false;

    public static bool IsLeaving = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        ResetPatienceTimer();
        OrderChance = Random.Range(1, 100);
        IsLeaving = false;
    }

    // Update is called once per frame
    void Update() {

        CustomerIsTryingToOrder();
    }

    public void CustomerIsTryingToOrder() {

        //start the patience timer
        if (CustomerIsWaiting()) {

            if (OrderChance <= OrderGasChance) {
                //order gas
                Debug.Log("gas");
            }
            else {
                //order snacks
                Debug.Log("snacks");
                GreedValue = Random.Range(1, 10);
            }

            if (ZeroPatience()) {
                IsLeaving = true;
                //Debug.Log("the customer just left you :( ");

                //leave "destroy it self"
                Destroy(gameObject);

                //ResetPatienceTimer();
                //InteractingWithCustomer();
            }
        }
    }

    bool CustomerIsWaiting() {

        if (IsInteracting) {
            //begin the waiting game
            CurrentPatienceTimer -= Time.deltaTime;
            return IsInteracting;
        }
        return IsInteracting;
    }

    void InteractingWithCustomer() {
        IsInteracting = !IsInteracting;
    }

    bool ZeroPatience() {
        return CurrentPatienceTimer <= 0;
    }

    public bool IsCustomerLeaving() {
        return IsLeaving;
    }

    void ResetPatienceTimer() {
        CurrentPatienceTimer = MaxPatienceTimer;
    }

    //---- IClickReaction ----//
    public void OnClickReaction() {
        InteractingWithCustomer();
    }
}
