using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    public Checkpoint CurrentCheckpoint;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SetCheckpoint(Checkpoint newCheckpoint)
    {
        if (CurrentCheckpoint != null)
        {
            CurrentCheckpoint.SetInactive();
        }

        CurrentCheckpoint = newCheckpoint;
        CurrentCheckpoint.SetActive();
    }
}