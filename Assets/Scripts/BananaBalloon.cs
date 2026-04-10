using UnityEngine;

public class BananaBalloon : MonoBehaviour
{

    private bool collected = false;

    public int value = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;


        if (other.CompareTag("Projectile"))
        {
            collected = true;

            Destroy(other.gameObject);
            Destroy(gameObject);

            CollectableUI.Instance.AddCollectable(value);
        }
    }
}
