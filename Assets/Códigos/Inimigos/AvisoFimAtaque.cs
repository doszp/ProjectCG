using UnityEngine;

public class AvisoFimAtaque : StateMachineBehaviour
{
    // Esta função é chamada automaticamente pelo Unity no exato momento 
    // em que a animação de ataque chega a 100% e começa a sair do estado.
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Procura o script de combate na raiz do personagem e destrava-o
        MovimentacaoInimigo combate = animator.GetComponentInParent<MovimentacaoInimigo>();
        if (combate != null)
        {
            combate.FimDoAtaque();
        }
    }
}