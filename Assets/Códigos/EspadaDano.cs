using UnityEngine;

public class EspadaDano : MonoBehaviour
{
    public float danoDaEspada = 50f; 
    public Animator animadorJogador;

    private void OnTriggerEnter(Collider other)
    {
        if (animadorJogador != null)
        {
            AnimatorStateInfo estadoAtual = animadorJogador.GetCurrentAnimatorStateInfo(0);

            if (estadoAtual.IsName("Idle") || estadoAtual.IsName("Running"))
            {
                return;
            }
        }

        VidaInimigo vidaDoMonstro = other.GetComponent<VidaInimigo>();

        if (vidaDoMonstro != null)
        {
            vidaDoMonstro.TomarDano(danoDaEspada);
        }
    }
}