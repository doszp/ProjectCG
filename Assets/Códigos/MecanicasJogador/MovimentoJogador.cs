using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentoJogador : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    [SerializeField] Transform transformModel;
    [SerializeField] private Animator anim;
    [SerializeField] MovimentoCamera camJogador;

    InputAction inputMover;
    InputAction inputPular;
    InputAction inputCair;
    InputAction inputAtacar; // VARIÁVEL ADICIONADA PARA O ATAQUE
    InputAction inputCorrer;    

    [SerializeField] float rapidez = 5f;
    [SerializeField] float multiplicadorRapidezCorrida = 1.35f; // Um fator adicionado quando o jogador está correndo
    [SerializeField] float gravidade = 10f;
    [SerializeField] float multiplicadorGravidadePuloVariavel = 2.5f; // Um fator adicionado quando o jogador não segura o botão de pulo
    [SerializeField] float forçaPulo = 5f;
    [SerializeField] float velocidadeGiro = 15f;

    [SerializeField] float accelMovimento = 0.02f; // Fator da "fricção" do SmoothDamp

    // Para que o player espere para poder atacar e nao atrapalhar a animacao
    [SerializeField] float tempoEntreAtaques = 0.7f;
    float proximoAtaqueDisponivel = 0f;
    public bool Atacando => proximoAtaqueDisponivel <= tempoEntreAtaques;

    [SerializeField] LayerMask chaoLayer; // Layer usada para identificar o tipo de coisas que o jogador pode andar; Evita que o Raycast detecte Colliders Triggers

    float anguloAlvo = 0f;
    Vector2 dirMovimento;
    float velocidadeVertical = 0;
    Vector3 velocidadePlanarAtual = Vector3.zero;
    Vector3 velocidadePlanarSuavização = Vector3.zero; // usado para suavizar a velocidade planar; Não usar ela diretamente, usar a velocidadePlanarAtual
    private float fatorCorrida = 1;

    public float RapidezAtual => VelocidadeAtual.magnitude; // Propriedade para acessar a velocidade atual total do jogador, útil para animações e outras lógicas de jogo.
    public float RapidezAtualPlanar => velocidadePlanarAtual.magnitude; // Propriedade para acessar a velocidade atual planar do jogador, útil para animações e outras lógicas de jogo.
    public Vector3 VelocidadeAtual => velocidadePlanarAtual * fatorCorrida + Vector3.up * velocidadeVertical + VelocidadePlataforma;
    public Vector3 VelocidadeAtualPlanar => velocidadePlanarAtual * fatorCorrida; // NAO CONSIDERA AS PLATAFORMAS
    
    bool flip = false;
    bool noChao = false;
    bool jaPulou = false;
    bool empurrando = false; // Se o jogador está tentando empurrar algo

    public bool podeAtacar = true;
    public bool podeAcenderFogueiras = true;

    private Vector3 VelocidadePlataforma;

    [SerializeField] string tagEmpurravel;
    [SerializeField] float forçaEmpurrão = 2f;
    [SerializeField] float tempoParaEmpurrar = 0.35f; // O Tempo em segundos para que o jogador realmente comece a empurrar 
    private float empurraoTimer = 0; // Um timer para ditar o processo de empurrar algo
    Rigidbody EmpurrandoAtualmente; // Variável para armazenar o Rigidbody do objeto que o jogador está empurrando atualmente; Se null o jogador não está empurrando nada.
    Vector3 DirEmpurrão; // Em qual direção que o jogador está empurrando o objeto empurrável
    public bool RealmenteEmpurrando => empurraoTimer >= tempoParaEmpurrar && empurrando; // Diz se o jogador realmente está empurrando algo


    void Awake()
    {
        inputMover = InputSystem.actions.FindAction("Move");
        inputPular = InputSystem.actions.FindAction("Jump");
        inputCair = InputSystem.actions.FindAction("Fall");
        inputAtacar = InputSystem.actions.FindAction("Attack"); // INICIALIZANDO O BOTÃO DE ATAQUE
        inputCorrer = InputSystem.actions.FindAction("Sprint");

        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
    }


    void Update()
    {
        // Se o controller estiver desligado ou não existir, para o código na hora
        // Isso evita que o BoxCast tente ler os 'bounds' vazios e trave o Unity!
        VelocidadePlataforma = Vector3.zero;

        if (controller == null || !controller.enabled)
        {
            if (anim != null) 
                anim.SetFloat("VelH", 0f);
            return;
        }
        
        EnquantoMorto();

        var inputJogador = inputMover.ReadValue<Vector2>(); // Lê o valor de WASD do jogador; A-D são o eixo x do vetor e W-S são o eixo y do vetor.
        dirMovimento = inputJogador.x * Vector3.right;

        // Usado para verificar se o jogador está ou não no Chao, usando um BoxCast para detectar colisões com o chão.
        Vector3 caixaPe = new(controller.bounds.extents.x, 0.001f, controller.bounds.extents.z);
        noChao = Physics.BoxCast(controller.bounds.center, caixaPe, Vector3.down, out RaycastHit hitInfo, Quaternion.identity, controller.bounds.extents.y + 0.1f, chaoLayer);

        if (noChao && hitInfo.collider == null)
        {
            noChao = false;
        }

        // Impede que o ground check considere triggers como chão válido
        if (noChao && hitInfo.collider.isTrigger)
            noChao = false;

        // Verifica se o jogador está em cima de uma plataforma móvel; Se sim,
        // adiciona a velocidade da plataforma móvel à velocidade do jogador, para que ele se mova junto com a plataforma.
        if (noChao && hitInfo.collider.transform.TryGetComponent(out PlataformaMovelColisor plataforma))
        {
            VelocidadePlataforma = plataforma.PlataformaMovel.VelocidadeAtual;
        }

        Vector3 movimentoHorizontalAlvo = new();
        movimentoHorizontalAlvo.x = dirMovimento.x * rapidez;

        // Serve para adicionar uma aceleração suave ao movimento, evitando mudanças bruscas de velocidade
        velocidadePlanarAtual = Vector3.SmoothDamp(velocidadePlanarAtual, movimentoHorizontalAlvo, ref velocidadePlanarSuavização, accelMovimento);

        // Serve para parar totalmente o jogador quando a velocidade for muito baixa, evitando movimentos indesejados.
        // É necessário pois o SmoothDamp nunca chega exatamente à 0, só se aproxima disso;
        if (velocidadePlanarAtual.magnitude <= 1e-3f)
            velocidadePlanarAtual = Vector3.zero;
        
        bool inputPulo = inputPular.IsPressed();        

        if (noChao)
        {
            // Jogador pode pular denovo e a velocidade vertical é definida para 0.
            if (velocidadeVertical < 0)
            {
                velocidadeVertical = 0;
            }

            jaPulou = false;

            // Pulo do jogador            
            if (inputPular.WasPressedThisFrame() && !jaPulou)
            {
                velocidadeVertical += forçaPulo;
                jaPulou = true;
            }
        }
        else
        {
            // Realiza o pulo variável, aumentando a gravidade enquanto o jogador não estiver pressionando o botão de pulo            
            if (!inputPulo && velocidadeVertical >= 0)
            {                
                velocidadeVertical -= gravidade * multiplicadorGravidadePuloVariavel * Time.deltaTime;
            }
            else
            {                
                velocidadeVertical -= gravidade * Time.deltaTime;
            }                
        }

        if (inputCorrer.IsPressed())
            fatorCorrida = multiplicadorRapidezCorrida;
        else
            fatorCorrida = 1;

        FliparJogador();

        Vector3 movimentoFinal = velocidadePlanarAtual * fatorCorrida + Vector3.up * velocidadeVertical + VelocidadePlataforma;

        if (noChao)
        {
            movimentoFinal = Quaternion.FromToRotation(Vector3.up, hitInfo.normal) * movimentoFinal;
        }

        controller.Move(movimentoFinal * Time.deltaTime); // Move o personagem, detectando colisões

        Vector3 curPos = controller.transform.position;
        controller.transform.position = new(curPos.x, curPos.y, 0); // Garante que o jogador fique sempre em Z = 0 

        SetParamAnimação();        
        AtaqueJogador();
    }

    private void FixedUpdate()
    {
        ExecutarEmpurrão();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Caixa"))
        {            
            ComeçarEmpurrão(other.attachedRigidbody);
        }
    }

    private void OnTriggerExit(Collider other)
    {        
        if (other.transform.CompareTag("Caixa") && other.attachedRigidbody == EmpurrandoAtualmente)
        {            
            PararEmpurrão();
        }
    }


    private void ComeçarEmpurrão(Rigidbody rb)
    {
        EmpurrandoAtualmente = rb;
        DirEmpurrão = VelocidadeAtualPlanar.normalized;
        empurrando = true;
    }

    // Executa o empurrão no Rigidbody Selecionado;    
    private void ExecutarEmpurrão()
    {
        if (EmpurrandoAtualmente == null)
            return;

        empurraoTimer = Mathf.Clamp(empurraoTimer + Time.deltaTime, 0, tempoParaEmpurrar);

        if (empurraoTimer < tempoParaEmpurrar)
            return;

        // Começou empurrando para uma direção, agora está movendo para a outra. Parar de empurrar
        if (DirEmpurrão != VelocidadeAtualPlanar.normalized)
        {
            PararEmpurrão();
            return;
        }

        if (RapidezAtualPlanar > 0)
        {            
            EmpurrandoAtualmente.AddForce(VelocidadeAtualPlanar.normalized * forçaEmpurrão, ForceMode.Force);
        }
    }

    private void PararEmpurrão()
    {
        EmpurrandoAtualmente = null;
        DirEmpurrão = Vector3.zero;
        empurrando = false;
        empurraoTimer = 0;
    }

    
    private void EnquantoMorto()
    {
        VidaPersonagem vida = GetComponent<VidaPersonagem>();
        if (vida != null && vida.EstaMorto)
        {
            if (anim != null)
                anim.SetFloat("VelH", 0f);
            return;
        }
    }

    private void FliparJogador()
    {
        Quaternion rotacaoAlvo = Quaternion.Euler(0f, anguloAlvo, 0f);

        if (dirMovimento.x < 0 && !flip)
        {
            //transformModel.Rotate(Vector3.up * 180);
            anguloAlvo = 180f;
            flip = true;
        }
        else if (dirMovimento.x > 0 && flip)
        {
            //transformModel.Rotate(Vector3.up * 180);
            anguloAlvo = 0f;
            flip = false;
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, Time.deltaTime * velocidadeGiro);
    }

    private void SetParamAnimação()
    {
        anim.SetBool("NoChao", noChao);
        anim.SetFloat("VelH", Mathf.Abs(dirMovimento.x));
        anim.SetBool("Fogo", podeAcenderFogueiras);
        anim.SetBool("Empurrar", RealmenteEmpurrando);
    }

    private void AtaqueJogador()
    {
        if (podeAtacar == false)
            return;

        if (RealmenteEmpurrando == true)
            return;

        if (proximoAtaqueDisponivel <= tempoEntreAtaques)
        {
            proximoAtaqueDisponivel += Time.deltaTime;
        }        

        // DETECTA O CLIQUE DO MOUSE de forma segura
        if (inputAtacar != null && inputAtacar.WasPressedThisFrame())
        {
            //adicionei a condição para verificar se o ataque pode ser realizado
            if (proximoAtaqueDisponivel >= tempoEntreAtaques)
            {
                anim.SetTrigger("Atacar");
                proximoAtaqueDisponivel = 0;
                camJogador.SetAnimaçãoAtaque();
            }
        }
    }

}
