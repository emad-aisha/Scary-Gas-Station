using System.Collections;
using UnityEngine;

public class Customer : MonoBehaviour, IClickReaction {
    [Header("Characterist")]
    [SerializeField] float MaxPatienceTimer = 3f;
    [SerializeField] float BlackOutMultiplier = 0.3f;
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

    [Header("Snacks/Sodas")]
    [SerializeField] string[] SnacksAndSoda;

    [Header("Gas")]
    [SerializeField] int MaxGasStations = 4;


    [Header("Debug")]
    [SerializeField] bool IsBlackOut = false;
    [SerializeField] bool IsInteracting = false;

    bool IsDoneOrdering = true;
    public static bool IsLeaving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        ResetPatienceTimer();
        OrderChance = Random.Range(1, 100);
        GreedValue = Random.Range(0, 9);
        IsLeaving = false;
    }

    // Update is called once per frame
    void FixedUpdate() {
        //start the patience timer
        CustomerIsWaiting();
        CustomerIsTryingToOrder();
    }

    void CustomerIsTryingToOrder() {


        if (IsDoneOrdering == false) {

            if (OrderChance <= OrderGasChance) {
                //order gas
                int RandomGasNumber = Random.Range(1, MaxGasStations);
                Debug.Log("Gas number: " + RandomGasNumber);
                IsDoneOrdering = true;
            }
            else {
                //order snacks/Sodas
                for (int i = 0; i < GreedValue; i++) {
                    Debug.Log("I want a " + SnacksAndSoda[Random.Range(1, SnacksAndSoda.Length)] + " Order number: " + i);
                }
                IsDoneOrdering = true;

            }

        }
        if (ZeroPatience()) {
            //Debug.Log("the customer just left you :( ");
            IsLeaving = true;

            //leave "destroy it self"
            Destroy(gameObject);
        }
    }

    bool CustomerIsWaiting() {

        if (IsInteracting) {
            //begin the waiting game

            if (IsBlackOut) {

                CurrentPatienceTimer -= Time.deltaTime * BlackOutMultiplier;
            }
            else {

                CurrentPatienceTimer -= Time.deltaTime;
            }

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
        IsDoneOrdering = false;
    }
}
