using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Image crosshair;

    [Header("Input Actions")]
    public InputActionReference primaryFireAction;
    public InputActionReference alternateFireAction;

    [Header("Shooting")]
    [SerializeField] private GameObject coconutPrefab;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float shootForce = 20f;
    [SerializeField] private float spawnDistance = 1.0f;

    private bool isInShootMode = false;
    private bool prevLeftClick = false;
    private bool prevRightClick = false;

    void Start()
    {
        if (crosshair != null)
            crosshair.enabled = false;

        isInShootMode = false;
    }

    void Update()
    {
        bool isCrouching = playerMovement.crouchAction.action.IsPressed();
        bool leftClick = primaryFireAction.action.IsPressed();
        bool rightClick = alternateFireAction.action.IsPressed();

        // Toggling Shootmode Logic
        if (rightClick && !prevRightClick && isCrouching)
        {
            ToggleShootMode();
        }

        // Shooting Logic
        if (isInShootMode && leftClick && !prevLeftClick)
        {
            Shoot();
        }

        prevRightClick = rightClick;
        prevLeftClick = leftClick;
    }

    private void ToggleShootMode()
    {
        isInShootMode = !isInShootMode;

        if (crosshair != null)
            crosshair.enabled = isInShootMode;
    }

    private void Shoot()
    {
        if (coconutPrefab == null || cameraTransform == null || Coconut.activeCoconuts >= Coconut.maxCoconuts) 
            return;

        Vector3 spawnPos = cameraTransform.position + cameraTransform.forward * spawnDistance;

        GameObject coconut = Instantiate(coconutPrefab, spawnPos, Quaternion.identity);

        Rigidbody rb = coconut.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = cameraTransform.forward * shootForce;
        }
    }
}