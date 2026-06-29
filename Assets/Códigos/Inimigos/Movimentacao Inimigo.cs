using UnityEngine;

public class MovimentacaoInimigo : MonoBehaviour
{
    [Header("Patrulha (Waypoints)")]
    public Transform pontoA;
    public Transform pontoB;
    public float velocidadePatrulha = 1.5f;
    private Transform alvoPatrulhaAtual;

    [Header("Persegui��o")]
    public float velocidadePerseguicao = 3.5f;
    private Transform jogadorAlvo; // S� � preenchido quando o jogador entra na �rea

    // Vari�veis de Estado
    private bool estaPerseguindo = false;
    private Rigidbody rb;
    private Animator animator;
    private bool viradoParaDireita = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        // Come�a a ir para o Ponto A
        alvoPatrulhaAtual = pontoA;
    }

    void Update()
    {
        if (estaPerseguindo && jogadorAlvo != null)
        {
            PerseguirJogador();
        }
        else
        {
            PatrulharArea();
        }
    }

    // --- A M�GICA DA ZONA INVIS�VEL (TRIGGER) ---

    // Quando algo ENTRA na caixa invis�vel do Zumbi
    private void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player")) // Certifique-se de que o seu Detetive tem a Tag "Player"!
        {
            estaPerseguindo = true;
            jogadorAlvo = outro.transform;
            Debug.Log("Intruso na �rea! Atacar!");
        }
    }

    // Quando algo SAI da caixa invis�vel
    private void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            estaPerseguindo = false;
            jogadorAlvo = null;
            Debug.Log("Perdi-o de vista. Voltando � patrulha.");
        }
    }

    // --- L�GICA DE MOVIMENTO ---

    private void PatrulharArea()
    {
        animator.SetBool("Correndo", true);

        // Move o zumbi na dire��o do ponto atual
        float direcaoX = Mathf.Sign(alvoPatrulhaAtual.position.x - transform.position.x);
        rb.linearVelocity = new Vector3(direcaoX * velocidadePatrulha, rb.linearVelocity.y, 0);
        OlharPara(direcaoX);

        // Se chegou muito perto do ponto atual, troca para o outro ponto
        if (Mathf.Abs(transform.position.x - alvoPatrulhaAtual.position.x) < 0.5f)
        {
            alvoPatrulhaAtual = (alvoPatrulhaAtual == pontoA) ? pontoB : pontoA;
        }
    }

    private void PerseguirJogador()
    {
        animator.SetBool("Correndo", true);

        float direcaoX = Mathf.Sign(jogadorAlvo.position.x - transform.position.x);
        rb.linearVelocity = new Vector3(direcaoX * velocidadePerseguicao, rb.linearVelocity.y, 0);
        OlharPara(direcaoX);

        // Aqui voc� pode adicionar a l�gica de dist�ncia curta para o ataque (como fizemos antes!)
    }

    private void OlharPara(float direcaoX)
    {
        if (direcaoX > 0 && !viradoParaDireita) Girar();
        else if (direcaoX < 0 && viradoParaDireita) Girar();
    }

    private void Girar()
    {
        viradoParaDireita = !viradoParaDireita;
        transform.Rotate(0f, 180f, 0f);
    }
}