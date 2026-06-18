using UnityEngine;

public class BotaoPressao : MonoBehaviour
{
    [Header("Configurações do Botão")]
    public GameObject parteMovelBotao; 
    public Vector3 deslocamentoAoPressionar = new Vector3(0, -0.05f, 0); // botao "afunda"

    [Header("Configurações da Porta")]
    [SerializeField] PortaAtivavel Porta;

    private Vector3 posicaoOriginalBotao;
    private bool estaAtivado = false;

    void Start()
    {
        //posição inicial cilindro
        if (parteMovelBotao != null)
            posicaoOriginalBotao = parteMovelBotao.transform.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        //verifica objeto entrou no sensor Tag "Caixa"
        if (!estaAtivado)
        {
            estaAtivado = true;
            Porta.Ativar();

            //efeito visual de clique
            if (parteMovelBotao != null)
                parteMovelBotao.transform.localPosition = posicaoOriginalBotao + deslocamentoAoPressionar;

            Debug.Log("Botão pressionado pela Caixa!");
        }
    }
}
