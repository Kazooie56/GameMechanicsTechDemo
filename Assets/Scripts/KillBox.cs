using UnityEngine;

public class Killbox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Checkpoint checkpoint = CheckpointManager.Instance.CurrentCheckpoint;

        if (checkpoint == null) return;

        TeleportPlayer(other, checkpoint);
    }

    private void TeleportPlayer(Collider player, Checkpoint checkpoint)
    {
        CharacterController controller = player.GetComponent<CharacterController>();

        if (controller != null)
        {
            controller.enabled = false;
            player.transform.position = checkpoint.transform.position;
            controller.enabled = true;
        }
        else
        {
            player.transform.position = checkpoint.transform.position;
        }
    }
}