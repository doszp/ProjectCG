using UnityEngine;
using UnityEngine.UI;

public class BarraVidaBoss : MonoBehaviour
{
    [Header("Configurações do Boss")]
    public VidaInimiga vida; // Puxa o script do seu Boss
    public Image imagemPreenchimento; // A imagem vermelha da barra gigante

    private float vidaMaxima => vida.vidaMaxima; // Vida total do seu Boss
    float vidaAtual => vida.vidaAtual;

    private void Awake()
    {
        if(vida ==  null)
            vida = GetComponent<VidaInimiga>();
    }

    void Update()
    {
        if (vida != null && imagemPreenchimento != null)
        {
            // Faz o cálculo do preenchimento (fillAmount)
            imagemPreenchimento.fillAmount = vidaAtual / vidaMaxima;
        }
    }
}