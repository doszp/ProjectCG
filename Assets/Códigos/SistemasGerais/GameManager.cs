using UnityEngine;

public class GameManager : MonoBehaviour
{
    Checkpoint checkpointAtual;
    public Checkpoint CheckpointAtual => checkpointAtual;

    [SerializeField] private Checkpoint spawnPointInicial;

    public void Start()
    {
        checkpointAtual = spawnPointInicial;
    }

    public void SetCheckpoint(Checkpoint c)
    {
        checkpointAtual = c;        
    }

    public static void SetGameManager(ref GameManager instancia, Object objInstancia)
    {
        if (instancia == null)
        {
            Debug.LogError($"ERRO CRÍTICO: Esse {objInstancia.GetType()} não tem a referência do GameManager. Tentando encontrar um para continuar...", objInstancia);
            instancia = FindAnyObjectByType<GameManager>();
        }
    }

}
