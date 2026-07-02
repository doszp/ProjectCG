using UnityEngine;
using UnityEngine.InputSystem.XR;

public class MovimentacaoInimigo : MonoBehaviour
{
    [Header("Componentes")]
    [SerializeField] CharacterController cc;
    [SerializeField] Animator animator;
    [SerializeField] VidaPersonagem vidaPlayer;

    [Header("Movimento & Gravidade")]
    [SerializeField] float velocidadePatrulha = 1.5f;
    [SerializeField] float velocidadePerseguicao = 3.5f;
    [SerializeField] float gravidade = 10f;
    [SerializeField] float velocidadeY = 0f;
    [SerializeField] bool viradoParaDireita = true;
    [SerializeField] float velocidadeGiro = 15f;
    [SerializeField] LayerMask chaoLayer;

    [Header("Patrulha (Waypoints)")]
    [SerializeField] Transform pontoA;
    [SerializeField] Transform pontoB;
    [SerializeField] Transform alvoPatrulhaAtual;
    [SerializeField] float tempoPatrulha = 2f;

    [Header("Combate")]
    [SerializeField] float raioDeAtaque = 1.5f;
    [SerializeField] int quantidadeDeAtaques = 2;
    [SerializeField] float tempoEntreAtaques = 1f;
    [SerializeField] Transform jogador;
    private float cronometroAtaque = 0f;
    private bool estaPerseguindo = false;
    private bool matou => vidaPlayer.EstaMorto;
    private bool estaAtacando = false; // A nossa "Trava" de estado
    private bool correndo = false;
    private bool andando = false;
    private bool noChao = false;
    private float tempoImovel = 0f;
    private float anguloAlvo = 90f;
    private VidaInimiga vida;

    void Start()
    {
        if (animator  == null)
            animator = GetComponentInChildren<Animator>();
        if (cc ==  null)
            cc = GetComponent<CharacterController>();
        if (pontoA == null)
            pontoA = transform.parent.Find("Ponto A");
        if (pontoB == null)
            pontoB = transform.parent.Find("Ponto B");
        if (pontoA != null && pontoB != null)
            alvoPatrulhaAtual = pontoA;
        if (vida == null)
            vida = GetComponent<VidaInimiga>();
    }

    void Update()
    {
        if (cc.enabled == false) return;

        SetAnimacao();
        transform.position = new Vector3 (transform.position.x, transform.position.y, 0);
        AplicarGravidade();

        if (matou)
        {
            PerderAlvo();
            if (vida != null)
                vida.vidaAtual = vida.vidaMaxima;
        }

        // 1. A TRAVA: Se está atacando, não faz mais nada!
        if (estaAtacando)
        {
            // Move apenas no eixo Y (caindo) para ele não flutuar se atacar no ar
            cc.Move(new Vector3(0, velocidadeY, 0) * Time.deltaTime);
            return; // Bloqueia o resto do código
        }

        // 2. O COOLDOWN: O relógio só diminui se ele não estiver atacando
        if (cronometroAtaque > 0)
        {
            cronometroAtaque -= Time.deltaTime;
        }

        // 3. VERIFICAÇÃO DE DISTÂNCIA

        if (estaPerseguindo && jogador != null)
        {
            float distancia = Vector3.Distance(transform.position, jogador.position);

            if (distancia <= raioDeAtaque)
            {
                if (cronometroAtaque <= 0)
                {
                    Atacar();
                }
                else
                {
                    float direcaoX = Mathf.Sign(jogador.position.x - transform.position.x);
                    OlharPara(direcaoX);
                    correndo = false;
                    andando = false;
                }
                    
            }
            else if (distancia > raioDeAtaque)
            {
                PerseguirJogador();
            }
        }
        else if (pontoA != null && pontoB != null)
        {
            PatrulharArea();
        }
    }

    private void SetAnimacao()
    {
        animator.SetBool("Corre", correndo);
        animator.SetBool("Andando", andando);
    }

    // --- FÍSICA E GRAVIDADE ---
    private void AplicarGravidade()
    {
        // Usado para verificar se o jogador está ou não no Chao, usando um BoxCast para detectar colisões com o chão.
        Vector3 caixaPe = new(cc.bounds.extents.x, 0.001f, cc.bounds.extents.z);
        noChao = Physics.BoxCast(cc.bounds.center, caixaPe, Vector3.down, out RaycastHit hitInfo, Quaternion.identity, cc.bounds.extents.y + 0.1f, chaoLayer);

        if (noChao && hitInfo.collider == null)
        {
            noChao = false;
        }

        // Impede que o ground check considere triggers como chão válido
        if (noChao && hitInfo.collider.isTrigger)
            noChao = false;

        if (noChao)
        {
            velocidadeY = 0;
        }
        else
        {
            velocidadeY -= gravidade * Time.deltaTime;
        }
    }

    // --- A MAGICA DA ZONA INVISIVEL (TRIGGER) ---

    // Quando algo ENTRA na caixa invisivel
    public void AvistarJogador(Transform alvo)
    {
        estaPerseguindo = true;
        jogador = alvo;
        Debug.Log("Inimigo: O Alarme tocou! Perseguindo intruso!");
    }

    // Quando algo SAI da caixa invisivel
    public void PerderAlvo()
    {
        estaPerseguindo = false;
        jogador = null;
        Debug.Log("Inimigo: O jogador fugiu da sala. Voltando para a patrulha.");
    }

    // --- LOGICA DE MOVIMENTO ---

    private void PatrulharArea()
    {
        correndo = false;
        andando = true;

        if (tempoImovel <= 0)
        {
            alvoPatrulhaAtual = (alvoPatrulhaAtual == pontoA) ? pontoB : pontoA;
            tempoImovel = tempoPatrulha;
        }
        else if (Mathf.Abs(transform.position.x - alvoPatrulhaAtual.position.x) < 0.2f)
        {
            tempoImovel -= Time.deltaTime;
            correndo = false;
            andando = false;
            cc.Move(new Vector3(0, velocidadeY, 0) * Time.deltaTime);
            return;
        }

        float direcaoX = Mathf.Sign(alvoPatrulhaAtual.position.x - transform.position.x);

        // Junta o movimento horizontal com a gravidade vertical
        Vector3 movimento = new Vector3(direcaoX * velocidadePatrulha, velocidadeY, 0);
        cc.Move(movimento * Time.deltaTime);
        OlharPara(direcaoX);
    }

    private void PerseguirJogador()
    {
        correndo = true;
        andando = false;

        float direcaoX = Mathf.Sign(jogador.position.x - transform.position.x);
        Vector3 movimento = new Vector3(direcaoX * velocidadePerseguicao, velocidadeY, 0);

        cc.Move(movimento * Time.deltaTime);
        OlharPara(direcaoX);
    }

    private void OlharPara(float direcaoX)
    {
        Quaternion rotacaoAlvo = Quaternion.Euler(0f, anguloAlvo, 0f);

        if (direcaoX > 0 && viradoParaDireita)
        {
            anguloAlvo = 90f;
            viradoParaDireita = false;
        }
        else if (direcaoX < 0 && !viradoParaDireita)
        {
            anguloAlvo = 270f;
            viradoParaDireita = true;
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, Time.deltaTime * velocidadeGiro);
    }

    private void Atacar()
    {
        estaAtacando = true;
        correndo = false;
        andando = false;

        int ataqueSorteado = Random.Range(0, quantidadeDeAtaques);
        animator.SetInteger("TipoAtaque", ataqueSorteado);
        animator.SetTrigger("Atacar");

        cronometroAtaque = tempoEntreAtaques;
    }

    void OnDrawGizmosSelected()
    {
        // Define a cor da linha (vermelho para ataque)
        Gizmos.color = Color.red;

        // Desenha uma esfera vazada (WireSphere) usando a posição do inimigo e a variável do raio
        Gizmos.DrawWireSphere(transform.position, raioDeAtaque);
    }

    // --- A CHAVE DO SISTEMA ---
    // Esta função será chamada pela própria animação quando o golpe terminar!
    public void FimDoAtaque()
    {
        estaAtacando = false; // Destrava o inimigo, permitindo que ele volte a andar
    }
}