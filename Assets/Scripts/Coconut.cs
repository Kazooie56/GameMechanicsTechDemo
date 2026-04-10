using UnityEngine;

public class Coconut : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float timeTillDespawn = 1.75f;
    public static int activeCoconuts = 0;
    public static int maxCoconuts = 4;

    private void OnEnable()
    {
        activeCoconuts++;
    }

    private void OnDisable()
    {
        activeCoconuts--;
    }

    void Start()
    {
        Destroy(gameObject, timeTillDespawn);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            return;

        Destroy(gameObject);
    }
}