using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;

public class Teleportation : MonoBehaviour
{
    [SerializeField] private ParticleSystem padParticles;

    public Transform targetPad;                 // tp location

    public InputActionReference crouchAction;   // crouching
    private PlayerMovement player;              // player controller

    public Image fadeImage;                     // black screen image
    public float fadeDuration = 0.4f;

    // Renderers in Unity are what's responsible for the objects visuals
    public Renderer padRenderer;    

    // 0 = 0, 1 = 255 when working with Alpha
    private float inactiveAlpha = 0f;

    // bug fixes
    private bool padActivated = false;
    public float padActivateDuration = 1f;
    private bool teleportInProgress = false;

    private void Start()
    {
        Color color = padRenderer.material.color;
        color.a = inactiveAlpha;
        padRenderer.material.color = color;
    }

    private void OnEnable()
    {
        crouchAction.action.performed += OnCrouchPressed;
    }

    private void OnDisable()
    {
        crouchAction.action.performed -= OnCrouchPressed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        player = other.GetComponent<PlayerMovement>();

        if (!padActivated)
        {
            padActivated = true;
            StartCoroutine(ActivatePadVisual());
            return;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
        }
    }

    private void OnCrouchPressed(InputAction.CallbackContext context)
    {
        Teleportation target = targetPad.GetComponent<Teleportation>();

        // target and player need to exist. Pad needs to be on, and teleport isn't off cooldown or already happening
        if (teleportInProgress || target == null || player == null || !target.padActivated || !player.CanTeleport())
        {
            return;
        }

        // distance check between player and platform
        float distance = Vector3.Distance(player.transform.position, transform.position);
        if (distance > 2f)
        {
            return;
        }

        // Play particles on the source pad
        if (padParticles != null)
        {
            padParticles.Play();
        }

        // Also play particles on the destination pad
        if (target.padParticles != null)
        {
            target.padParticles.Play();
        }


        Vector3 targetPos = targetPad.position;
        // offset to prevent clipping
        targetPos.y += 1f; 

        PlayerMovement teleportPlayer = player;
        teleportPlayer.StopMovement();

        StartCoroutine(TeleportFade(teleportPlayer, targetPos));
    }

    private IEnumerator ActivatePadVisual()
    {
        float time = 0f;

        Color color = padRenderer.material.color;

        while (time < padActivateDuration)
        {
            float alpha = Mathf.Lerp(inactiveAlpha, 1f, time / padActivateDuration);
            padRenderer.material.color = new Color(color.r, color.g, color.b, alpha);

            time += Time.deltaTime;
            yield return null;
        }

        padRenderer.material.color = new Color(color.r, color.g, color.b, 1f);
    }

    // this is the darkness image
    private IEnumerator TeleportFade(PlayerMovement teleportPlayer, Vector3 targetPos)
    {

        teleportInProgress = true;

        if (fadeImage == null)
        {
            Debug.LogWarning("Fade image not assigned");
            teleportInProgress = false;
            yield break;
        }

        yield return StartCoroutine(Fade(0f, 1f));
        teleportPlayer.TeleportTo(targetPos);
        yield return StartCoroutine(Fade(1f, 0f));

        teleportInProgress = false;
    }

    private IEnumerator Fade(float start, float end)
    {
        float time = 0f;

        Color color = fadeImage.color;

        while (time < fadeDuration)
        {
            float transparency = Mathf.Lerp(start, end, time / fadeDuration);
            fadeImage.color = new Color(color.r, color.g, color.b, transparency);

            time += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = new Color(color.r, color.g, color.b, end);
    }
}
