using UnityEngine;

public class ControladorJogadorNivel1 : MonoBehaviour
{
    [SerializeField] GameObject tochaJogador;
    [SerializeField] GameObject espadaJogador;
    [SerializeField] MovimentoJogador controleJogador;

    private void Awake()
    {
        tochaJogador.SetActive(false);
        espadaJogador.SetActive(false);
    }

    private void Start()
    {
        // Está em Start e não em Awake pois em MovimentoJogador no Awake essas variáveis são marcadas como true
        controleJogador.podeAtacar = false;
        controleJogador.podeAcenderFogueiras = false;
    }

    public void TochaObtida()
    {
        tochaJogador.SetActive(true);
        controleJogador.podeAcenderFogueiras = true;
    }

    public void EspadaObtida()
    {
        espadaJogador.SetActive(true);
        controleJogador.podeAtacar = true;
    }

}
