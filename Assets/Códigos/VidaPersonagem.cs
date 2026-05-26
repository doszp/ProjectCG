using UnityEngine;

public class VidaPersonagem : MonoBehaviour
{
    public float vidaMaxima = 100f;
    private float vidaAtual;

    //controla o visual da barra
    public ControladorBarraVida barraVidaUI;

    void Start()
    {
        //jogo começa com vida cheia
        vidaAtual = vidaMaxima;

        if (barraVidaUI != null)
        {
            barraVidaUI.AtualizarBarraVida(vidaAtual, vidaMaxima);
        }

        // TESTE SEGURO: Assim que der Play, ele já toma 40 de dano para testar!
        ReceberDano(40f);
    }

    public void ReceberDano(float quantidadeDano)
    {
        vidaAtual -= quantidadeDano;
        vidaAtual = Mathf.Clamp(vidaAtual, 0f, vidaMaxima);

        if (barraVidaUI != null)
        {
            barraVidaUI.AtualizarBarraVida(vidaAtual, vidaMaxima);
        }

        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    void Morrer()
    {
        Debug.Log("O personagem morreu!");
    }
}