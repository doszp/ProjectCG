using UnityEngine;

public class MovimentoGrade : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [SerializeField] float alturaSubida = 5.0f;
    [SerializeField] float velocidade = 2.0f;

    //adicionad para grade conhocer boss
    [Header("Gatilho do Boss")]
    [SerializeField] Boss scriptDoBoss;

    [SerializeField] float tempoEsperaBoss = 1.5f; //adicionada para boss esperar a grade subir toda antes de ativar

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

        //adicionada para esperar a grade subir ate certa altura antes de ativar o boss
        Invoke(nameof(ChamarBossAposEspera), tempoEsperaBoss);
    }
    //adicionada: grade ativa, espera, boss ativa
    private void ChamarBossAposEspera()
    {
        if (scriptDoBoss != null)
        {
            scriptDoBoss.ActivarBoss();
        }
        else
        {
            Debug.LogError("Ei! Você esqueceu de arrastar o Boss1 para o Inspector da Grade!");
        }
    }
}