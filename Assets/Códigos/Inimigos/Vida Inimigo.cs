using UnityEngine;

public class VidaInimiga : MonoBehaviour, ITomoDano
{
    [Header("Atributos de Vida")]
    public float vidaMaxima = 100f;
    public float vidaAtual;

    [Header("Componentes")]
    public Animator animator; // Arraste o Animator do personagem para cá
    public CharacterController cc; // Arraste o collider

    private void Start()
    {
        vidaAtual = vidaMaxima;

        // Tenta pegar o Animator automaticamente se você esquecer de arrastar no Inspector
        if (animator == null)
            animator = GetComponent<Animator>();
        if (cc == null)
            cc = GetComponent<CharacterController>();
    }

    // --- FUNÇÃO 1: DANO COM COLISÃO/ANIMAÇÃO ---
    public float AplicarImpacto(float quantiaDeDano)
    {
        vidaAtual -= quantiaDeDano;
        Debug.Log($"{gameObject.name} sofreu impacto de {quantiaDeDano}. Vida restante: {vidaAtual}");

        // Se tiver um Animator, dispara o gatilho da animação de Hit
        if (animator != null)
        {
            animator.SetTrigger("Dano");
        }

        VerificarMorte();

        return vidaAtual; // Retorna a vida restante
    }

    // --- FUNÇÃO 2: DANO PASSIVO/SEM REAÇÃO ---
    public float AplicarDano(float quantiaDeDano)
    {
        vidaAtual -= quantiaDeDano;
        Debug.Log($"{gameObject.name} sofreu dano de veneno/fogo de {quantiaDeDano}. Vida restante: {vidaAtual}");

        // Note que aqui NÃO chamamos a animação

        VerificarMorte();

        return vidaAtual;
    }

    // --- LÓGICA INTERNA ---
    private void VerificarMorte()
    {
        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    private void Morrer()
    {
        Debug.Log($"{gameObject.name} morreu!");

        // Dispara a animação de morte
        if (animator != null)
        {
            animator.SetBool("Morrer", true);
        }

        cc.enabled = false; // Desativa a colisão

        BoxCollider collider = GetComponent<BoxCollider>();

        if( collider != null ) 
            collider.enabled = false;
    }

    public void Reviver()
    {
        if(vidaAtual > 0)
        {
            Debug.Log("Inimigo vivo");
            return;
        }

        vidaAtual = vidaMaxima;

        if (animator != null)
        {
            animator.SetBool("Morrer", false);
        }

        cc.enabled = true;

        BoxCollider collider = GetComponent<BoxCollider>();

        if (collider != null)
            collider.enabled = true;
    }
}