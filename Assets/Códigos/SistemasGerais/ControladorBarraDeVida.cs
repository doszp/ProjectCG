using UnityEngine;
using UnityEngine.UI; 

public class ControladorBarraDeVida : MonoBehaviour
{    
    //guarda a imagem vermelha criada
    public Image imagemPreenchimento;

    [SerializeField] private float barWidth = 100;

    //chama quando personagem toma dano
    public void AtualizarBarraVida(float vidaAtual, float vidaMaxima)
    {
        // 0 (vazio) a 1 (totalmente cheio).

        float bar = vidaAtual / vidaMaxima * barWidth;
        imagemPreenchimento.rectTransform.sizeDelta = new(bar, 16);        
    }
}