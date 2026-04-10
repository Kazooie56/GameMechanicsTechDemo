using UnityEngine;

public class CollectableSpin : MonoBehaviour
{
    // 720f = 2 spins each second.
    public float rotationSpeed = 720f;

    void Update()
    {
        // This overload of Rotate does nothing for x or z,
        // but Y is rotated by the speed every ingame frame.
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
