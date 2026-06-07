using UnityEngine;
using UnityEngine.UI; 

public class ControladorBarraDeVida : MonoBehaviour
{
    //guarda a imagem vermelha criada
    public Image imagemPreenchimento;

    //chama quando personagem toma dano
    public void AtualizarBarraVida(float vidaAtual, float vidaMaxima)
    {
        // 0 (vazio) a 1 (totalmente cheio).
  
        imagemPreenchimento.fillAmount = vidaAtual / vidaMaxima;
    }
}