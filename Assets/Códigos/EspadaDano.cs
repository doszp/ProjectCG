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
                return; //a espada sá machuca na animacao de ataque
            }
        }

        MonstroMov vidaDoMonstro = other.GetComponent<MonstroMov>();

        if (vidaDoMonstro != null)
        {
            vidaDoMonstro.receberDano(danoDaEspada);
        }


        Boss vidaBoss = other.GetComponent<Boss>();

        if (vidaBoss != null)
        {
            vidaBoss.receberDano(danoDaEspada);
        }
        
    }
}