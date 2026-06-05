using UnityEngine;
using UnityEngine.UI;

public class BarraVidaBoss : MonoBehaviour
{
    [Header("Configurações do Boss")]
    public Boss scriptBoss; // Puxa o script do seu Boss
    public Image imagemPreenchimento; // A imagem vermelha da barra gigante

    private float vidaMaxima = 1000f; // Vida total do seu Boss

    void Update()
    {
        if (scriptBoss != null && imagemPreenchimento != null)
        {
            // Lê a vida atual do script do Boss
            float vidaAtual = scriptBoss.VidaAtual;

            // Faz o cálculo do preenchimento (fillAmount)
            imagemPreenchimento.fillAmount = vidaAtual / vidaMaxima;
        }
    }
}