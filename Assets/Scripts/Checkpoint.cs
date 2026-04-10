using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Renderer checkpointRenderer;
    [SerializeField] private Material offMaterial;
    [SerializeField] private Material onMaterial;

    private bool isActive;

    private void Start()
    {
        SetInactive();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        CheckpointManager.Instance.SetCheckpoint(this);
    }

    public void SetActive()
    {
        isActive = true;
        checkpointRenderer.material = onMaterial;
    }

    public void SetInactive()
    {
        isActive = false;
        checkpointRenderer.material = offMaterial;
    }

    public bool IsActive => isActive;
}