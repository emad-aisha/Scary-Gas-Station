using UnityEngine;

public class CoverRoute : MonoBehaviour
{
    [SerializeField] private Transform[] coverPoints;
    [SerializeField] private Transform despawnPoint;
    [SerializeField] private Transform spawnPoint;

    public int Count => coverPoints.Length;
    public Transform DespawnPoint => despawnPoint;

    public Transform SpawnPoint => spawnPoint;
    public Transform GetPoint(int index)
    {
        if (index < 0 || index >= coverPoints.Length)
        {
            return null;
        }
        return coverPoints[index];
    }


}
