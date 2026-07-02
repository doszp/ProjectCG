using UnityEngine;

public class AtaqueUivanteLobo : StateMachineBehaviour
{
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Procura o script de combate na raiz do personagem e destrava-o
        ReviverInimigo reviver = animator.GetComponentInParent<ReviverInimigo>();
        if (reviver != null)
        {
            reviver.ReviverAleatorio();
        }

        InimigoControleDeTocha control = animator.GetComponentInParent<InimigoControleDeTocha>();

        if (control != null)
        {
            control.DesligaTocha();
        }

    }
}
