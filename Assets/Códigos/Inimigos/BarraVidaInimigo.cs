using UnityEngine;
using UnityEngine.UI;
public class BarraVidaInimigo : MonoBehaviour

{

    public VidaInimiga vida;

    public Image imagemPreenchimento;



    private float vidaMaxima = 100f;



    void Update()

    {

        if (vida != null && imagemPreenchimento != null)

        {

            // Agora lemos o 'Get' seguro que ela criou!

            float vidaAtual = vida.vidaAtual;



            // Atualiza a barra de vida

            imagemPreenchimento.fillAmount = vidaAtual / vidaMaxima;

        }

    }

}