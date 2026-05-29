using UnityEngine;

public class MovimentoGrade : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [SerializeField] float alturaSubida = 5.0f;
    [SerializeField] float velocidade = 2.0f;

    private Vector3 posicaoInicial;
    private Vector3 posicaoFinal;
    private bool deveAbrir = false;

    // Permite que outros scripts leiam se a grade está aberta
    public bool EstaAberta => deveAbrir;

    void Start()
    {
        posicaoInicial = transform.position;
        posicaoFinal = posicaoInicial + new Vector3(0, alturaSubida, 0);
    }

    void Update()
    {
        if (deveAbrir)
        {
            transform.position = Vector3.MoveTowards(transform.position, posicaoFinal, velocidade * Time.deltaTime);
        }
    }

    public void AtivarGrade()
    {
        deveAbrir = true;
        Debug.Log("Sinal recebido! A grade está subindo.");
    }
}