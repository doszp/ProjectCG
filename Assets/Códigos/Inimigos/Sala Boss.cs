using UnityEngine;

public class SalaBoss : MonoBehaviour
{
    [SerializeField] public MovimentacaoInimigo inimigo;
    [SerializeField] public Transform barraVida;

    void Start()
    {
        if (inimigo == null)
            inimigo = GetComponentInChildren<MovimentacaoInimigo>();
        if(barraVida == null)
            barraVida = transform.Find("CanvasVidaInimigo");
        // Passa esses pontos para o script do Zumbi
        if (barraVida != null)
            barraVida.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            // O alarme tocou! Avisa o zumbi e passa a posição do jogador
            Avistado(outro.transform);
        }
    }

    private void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            // O jogador fugiu da sala. Avisa o zumbi para voltar à patrulha.
            Perdido();
        }
    }

    public void Avistado(Transform alvo)
    {
        inimigo.AvistarJogador(alvo);
        barraVida.gameObject.SetActive(true);
    }

    public void Perdido()
    {
        inimigo.PerderAlvo();
        barraVida.gameObject.SetActive(false);
    }


}
