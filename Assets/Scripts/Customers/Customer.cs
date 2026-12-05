using System.Collections;
using UnityEngine;

public class Customer : MonoBehaviour, IClickReaction {
    [Header("Characterist")]
    [SerializeField] float MaxPatienceTimer = 3f;
    [SerializeField] float SpawnRate = 2f;
    [SerializeField] int GreedValue = 1;

    float CurrentPatienceTimer;//Meter

    //[Header("Sounds/FX")]
    //[SerializeField] AudioClip CustomerWaiting;
    //[SerializeField] AudioClip CustomerIsLosingPatience;
    //[SerializeField] AudioClip CustomerIsTalking;
    //[SerializeField] AudioClip CustomerIsWalking;
    //[SerializeField] AudioClip CustomerLeftMoney;

    [Header("Debug")]
    [SerializeField] bool IsBlackOut = false;
    [SerializeField] bool IsLeaving = false;
    [SerializeField] bool IsInteracting = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        ResetPatienceTimer();
    }

    // Update is called once per frame
    void Update() {

        //start the patience timer
        CustomerIsWaiting();

        if (ZeroPatience()) {
            CustomerIsLeaving();
            Debug.Log("the customer just left you :( ");
            ResetPatienceTimer();
            InteractingWithCustomer();
        }
    }

    void CustomerIsWaiting() {

        if (IsInteracting) {
            //begin the waiting game
            CurrentPatienceTimer -= Time.deltaTime;
            Debug.Log("the customer is waiting now....");
        }
    }



    void InteractingWithCustomer() {
        IsInteracting = !IsInteracting;
    }

    bool ZeroPatience() {
        return CurrentPatienceTimer <= 0;
    }

    bool CustomerIsLeaving() {
        return IsLeaving = true;
    }

    void ResetPatienceTimer() {
        CurrentPatienceTimer = MaxPatienceTimer;
    }

    //---- IClickReaction ----//
    public void OnClickReaction() {
        InteractingWithCustomer();
    }
}
