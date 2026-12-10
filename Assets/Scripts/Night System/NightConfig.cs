using UnityEngine;

/// All the difficulty settings for one night. Create one asset per night
/// (Right-click > Create > Scary Gas Station > Night Config) and tune it in the Inspector.

[CreateAssetMenu(fileName = "Night", menuName = "Scary Gas Station/Night Config")]
public class NightConfig : ScriptableObject {
    [Header("Night")]
    public int nightNumber = 1;
    [TextArea] public string designNotes;

    [Header("Length")]
    [Tooltip("Real seconds per in-game hour. 60 = 6 minute night (12 AM - 6 AM).")]
    public float realSecondsPerHour = 60f;

    [Header("Entity AI")]
    [Tooltip("How aggressive the entity is. 0 = never moves.")]
    [Range(0, 20)] public int entityAiLevel = 1;
    [Tooltip("In-game hour the entity becomes active (0 = 12 AM, 1.5 = 1:30 AM).")]
    [Range(0f, 6f)] public float entityActiveHour = 0f;

    [Header("Customers")]
    [Tooltip("Seconds between customer spawn attempts. Lower = more customers.")]
    public float customerSpawnInterval = 30f;
    [Tooltip("How much customers ask for. Higher = bigger orders / more snacks.")]
    [Range(1, 10)] public int customerGreediness = 3;

    [Header("Customer Rush (optional)")]
    [Tooltip("Night 2: a wave of extra customers partway through the night.")]
    public bool hasCustomerRush = false;
    [Range(0f, 6f)] public float rushStartHour = 3f;
    [Tooltip("Spawn interval is divided by this during the rush. 2 = twice as many customers.")]
    public float rushSpawnMultiplier = 2f;

    [Header("Power")]
    [Tooltip("Power % the night starts with. Night 1 starts low to teach fuse replacing.")]
    [Range(0f, 100f)] public float startingPower = 100f;
}
