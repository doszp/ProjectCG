using UnityEngine;

public class MovimentoGrade : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [SerializeField] float alturaSubida = 5.0f; // Quantos metros a grade vai subir
    [SerializeField] float velocidade = 2.0f;   // Quão rápido ela vai subir

    private Vector3 posicaoInicial;
    private Vector3 posicaoFinal;
    private bool deveAbrir = false;

    void Start()
    {
        // Guarda a posição onde a grade começou no cenário
        posicaoInicial = transform.position;

        // Calcula a posição final dela lá no alto (eixo Y)
        posicaoFinal = posicaoInicial + new Vector3(0, alturaSubida, 0);
    }

    void Update()
    {
        // Se a alavanca der o sinal, move a grade suavemente para cima
        if (deveAbrir)
        {
            transform.position = Vector3.MoveTowards(transform.position, posicaoFinal, velocidade * Time.deltaTime);
        }
    }

    // Esta é a função que a sua alavanca chama!
    public void AtivarGrade()
    {
        deveAbrir = true;
        Debug.Log("Sinal recebido! A grade está subindo.");
    }
}