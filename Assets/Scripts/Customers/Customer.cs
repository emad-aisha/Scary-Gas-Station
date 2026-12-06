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
    int RandomGasNumber = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        ResetPatienceTimer();
        OrderChance = Random.Range(1, 100);
        GreedValue = Random.Range(0, 9);
        IsLeaving = false;
        RandomGasNumber = Random.Range(1, MaxGasStations);
        PlayerDataManager.instance.OnGasEvent += CheckGas;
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
        }
        return IsInteracting;
    }

    bool ZeroPatience() {
        return CurrentPatienceTimer <= 0;
    }

    public bool IsCustomerLeaving() => IsLeaving;

    void ResetPatienceTimer() {
        CurrentPatienceTimer = MaxPatienceTimer;
    }

    void CheckGas(int InputedGasNumber) {
        bool AskedForGas = OrderChance <= OrderGasChance;

        if (AskedForGas && InputedGasNumber == RandomGasNumber) {
            //pay
            Debug.Log("The customer paid you");
        }
        else {
            IsLeaving = true;

            //leave "destroy it self"
            Destroy(gameObject);
        }
    }

    //---- IClickReaction ----//
    public void OnClickReaction() {
        IsInteracting = true;
        IsDoneOrdering = false;
    }
}
