using UnityEngine;

public class EspadaDano : MonoBehaviour
{
    public float danoDaEspada = 50f; 
    public Animator animadorJogador;

    public Transform transformJogador; // Hack absurdo para evitar que a espada dê dano no jogador; TODO: Melhorar isso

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

        other.transform.TryGetComponent(out ITomoDano podeReceberDano);
        if (other.transform != transformJogador) // Hack absurdo para evitar que a espada dê dano no jogador; TODO: Melhorar isso
            podeReceberDano?.AplicarImpacto(danoDaEspada);        
        
    }
}