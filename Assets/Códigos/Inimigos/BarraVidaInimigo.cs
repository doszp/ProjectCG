using UnityEngine;
using UnityEngine.UI;
public class BarraVidaInimigo : MonoBehaviour

{
    public VidaInimiga vida;
    public Image imagemPreenchimento;
    private float vidaMaxima => vida.vidaMaxima;

    void Start()
    {
        if (vida == null)
            vida = GetComponent<VidaInimiga>();
        if (imagemPreenchimento == null)
            imagemPreenchimento = transform.Find("Preenchimento").GetComponent<Image>();
    }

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