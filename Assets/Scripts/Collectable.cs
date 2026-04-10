using UnityEngine;

public class Collectable : MonoBehaviour
{
    public int value = 1;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CollectableUI.Instance.AddCollectable(value);
            Destroy(gameObject);
        }
    }
}
