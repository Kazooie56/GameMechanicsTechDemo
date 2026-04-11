using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Renderer checkpointRenderer;
    [SerializeField] private Material offMaterial;
    [SerializeField] private Material onMaterial;

    // this fixes an issue where the starting checkpoint will have the off material while active.
    [SerializeField] private bool isStartingCheckpoint;

    public bool isActive;

    private void Start()
    {
        if (!isStartingCheckpoint)
        {
            SetInactive();
        }
        else
        {
            CheckpointManager.Instance.SetCheckpoint(this);
        }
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

    public bool IsActive()
    {
        return isActive;
    }
}