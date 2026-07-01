using UnityEngine;

public class SalaInimigo : MonoBehaviour
{
    [SerializeField] public MovimentacaoInimigo inimigo;

    void Start()
    {
        if (inimigo == null)
            inimigo = GetComponentInChildren<MovimentacaoInimigo>();

            // Passa esses pontos para o script do Zumbi
    }

    private void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            // O alarme tocou! Avisa o zumbi e passa a posição do jogador
            inimigo.AvistarJogador(outro.transform);
        }
    }

    private void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            // O jogador fugiu da sala. Avisa o zumbi para voltar à patrulha.
            inimigo.PerderAlvo();
        }
    }
}
