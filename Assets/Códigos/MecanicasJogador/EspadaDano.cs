using UnityEngine;

public class EspadaDano : MonoBehaviour
{
    public float danoDaEspada = 50f; 
    public Animator animadorJogador;

    public Transform transformJogador; // Hack absurdo para evitar que a espada dê dano no jogador; TODO: Melhorar isso
    [SerializeField] private MovimentoJogador controladorJogador;

    private void OnTriggerEnter(Collider other)
    {
        if (animadorJogador != null)
        {
            AnimatorStateInfo estadoAtual = animadorJogador.GetCurrentAnimatorStateInfo(2);

            if (!controladorJogador.Atacando)
            {
                return; //a espada sá machuca na animacao de ataque
            }
        }        

        other.transform.TryGetComponent(out ITomoDano podeReceberDano);
        if (other.transform != transformJogador) // Hack absurdo para evitar que a espada dê dano no jogador; TODO: Melhorar isso
            podeReceberDano?.AplicarImpacto(danoDaEspada);        
        
    }
}