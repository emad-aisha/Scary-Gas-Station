using UnityEngine;

public class Customer : MonoBehaviour
{
    [Header("Characterist")]
    [SerializeField] float MaXPatienceTimer = 3f;
    [SerializeField] float SpawnRate = 2f;
    [SerializeField] int GreedValue = 1;

    float CurrentPatienceTimer;//Meter

    [Header("Sounds/FX")]
    [SerializeField] AudioClip CustomerWaiting;
    [SerializeField] AudioClip CustomerIsLosingPatience;
    [SerializeField] AudioClip CustomerIsTalking;
    [SerializeField] AudioClip CustomerIsWalking;
    [SerializeField] AudioClip CustomerLeftMoney;

    [Header("Debug")]
    [SerializeField] bool IsBlackOut = false;
    [SerializeField] bool IsLeaving = false;
    [SerializeField] bool IsInteracting = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetPatienceTimer();
    }

    // Update is called once per frame
    void Update()
    {
        //start the patience timer
        CustomerIsWaiting();

        if (ZeroPatience())
        {
            CustomerIsLeaving();
            Debug.Log("the customer just left you :(");
            ResetPatienceTimer();
        }
    }

    void CustomerIsWaiting()
    {

        if (IsInteracting)
        {
            //begin the waiting game
            CurrentPatienceTimer -= Time.deltaTime;
            Debug.Log("the customer is waiting now....");
        }
    }



    public void InteractingWithCustomer()
    {
        IsInteracting = true;
        Debug.Log("InteractingWithCustomer....");
    }

    bool ZeroPatience()
    {
        return MaXPatienceTimer <= 0;
    }

    bool CustomerIsLeaving()
    {
        return IsLeaving = true;
    }

    void ResetPatienceTimer()
    {
        CurrentPatienceTimer = MaXPatienceTimer;
    }
}
