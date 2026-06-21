using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] Vector3 SpawnOffset;
    [SerializeField] GameManager GameManager;

    private void Awake()
    {
        GameManager.SetGameManager(ref GameManager, this);
    }

    public void SetAsCheckpoint()
    {
        GameManager.SetCheckpoint(this);
    }

    public Vector3 SpawnPointPos => transform.position + SpawnOffset;

}
