using UnityEngine;
using UnityEngine.UI;
public class BarraVidaInimigo : MonoBehaviour

{

    public MonstroMov scriptMonstro;

    public Image imagemPreenchimento;



    private float vidaMaxima = 100f;



    void Update()

    {

        if (scriptMonstro != null && imagemPreenchimento != null)

        {

            // Agora lemos o 'Get' seguro que ela criou!

            float vidaAtual = scriptMonstro.VidaAtual;



            // Atualiza a barra de vida

            imagemPreenchimento.fillAmount = vidaAtual / vidaMaxima;

        }

    }

}