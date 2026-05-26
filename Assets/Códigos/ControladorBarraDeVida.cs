using UnityEngine;
using UnityEngine.UI; 

public class ControladorBarraVida : MonoBehaviour
{
    // guarda a imagem vermelha criada
    public Image imagemPreenchimento;

    // função chamada quando personagem toma dano
    public void AtualizarBarraVida(float vidaAtual, float vidaMaxima)
    {
        // O fillAmount da Unity 0 (vazio) a 1 (totalmente cheio).
  
        imagemPreenchimento.fillAmount = vidaAtual / vidaMaxima;
    }
}