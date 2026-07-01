using UnityEngine;

public class ControladorNivel2 : MonoBehaviour
{

    [SerializeField] GameManager gameManager;
    [SerializeField] Fogueira fogueiraInicial;
    [SerializeField] Checkpoint checkpointFogueiraInicial;

    private void Start()
    {
        gameManager.SetCheckpoint(checkpointFogueiraInicial);
        fogueiraInicial.AtivarCompletamente();
    }

}
