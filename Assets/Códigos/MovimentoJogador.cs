using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentoJogador : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    [SerializeField] Transform transformModel;
    [SerializeField] private Animator anim;

    InputAction inputMover;
    InputAction inputPular;
    InputAction inputCair;

    [SerializeField] float rapidez = 5f;
    [SerializeField] float gravidade = 10f;
    [SerializeField] float forçaPulo = 5f;
    [SerializeField] float accelMovimento = 0.1f;

    [SerializeField] LayerMask chaoLayer; // Layer usada para identificar o tipo de coisas que o jogador pode andar; Evita que o Raycast detecte Colliders Triggers


    Vector2 dirMovimento;        
    float velocidadeVertical = 0;    
    Vector3 velocidadePlanarAtual = Vector3.zero;
    Vector3 velocidadePlanarSuavização = Vector3.zero; // usado para suavizar a velocidade planar; Não usar ela diretamente, usar a velocidadePlanarAtual

    public float velocidadeAtual => (velocidadePlanarAtual + Vector3.up * velocidadeVertical).magnitude; // Propriedade para acessar a velocidade atual total do jogador, útil para animações e outras lógicas de jogo.
    public float velocidadeAtualPlanar => velocidadePlanarAtual.magnitude; // Propriedade para acessar a velocidade atual planar do jogador, útil para animações e outras lógicas de jogo.

    bool flip = false;
    bool noChao = false;
    bool jaPulou = false;
    
    void Start()
    {
        inputMover = InputSystem.actions.FindAction("Move");
        inputPular = InputSystem.actions.FindAction("Jump");
        inputCair = InputSystem.actions.FindAction("Fall");

        if( anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }
    
    void Update()
    {
        var inputJogador = inputMover.ReadValue<Vector2>(); // Lê o valor de WASD do jogador; A-D são o eixo x do vetor e W-S são o eixo y do vetor. 
        dirMovimento = inputJogador.x * Vector3.right;

        // Usado para verificar se o jogador está ou não no Chao, usando um BoxCast para detectar colisões com o chão. 
        Vector3 caixaPe = new(controller.bounds.extents.x, 0.001f, controller.bounds.extents.z);
        noChao = Physics.BoxCast(controller.bounds.center, caixaPe, Vector3.down, out RaycastHit hitInfo, Quaternion.identity, controller.bounds.extents.y + 0.1f, chaoLayer);

        Vector3 movimentoHorizontalAlvo = new();
        movimentoHorizontalAlvo.x = dirMovimento.x * rapidez;

        // Serve para adicionar uma aceleração suave ao movimento, evitando mudanças bruscas de velocidade
        velocidadePlanarAtual = Vector3.SmoothDamp(velocidadePlanarAtual, movimentoHorizontalAlvo, ref velocidadePlanarSuavização, accelMovimento);         


        if (velocidadePlanarAtual.magnitude <= 1e-3f)
        {
            velocidadePlanarAtual = Vector3.zero; // Serve para parar totalmente o jogador quando a velocidade for muito baixa, evitando movimentos indesejados.
            // É necessário pois o SmoothDamp nunca chega exatamente à 0, só se aproxima disso;
        }


        if (noChao)
        {
            // Jogador pode pular denovo e a velocidade vertical é definida para 0.
            velocidadeVertical = 0;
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
            velocidadeVertical -= gravidade * Time.deltaTime;            
        }


        if ( dirMovimento.x < 0 && !flip)
        {
            transformModel.Rotate(Vector3.up * 180);
            flip = true;
        }
        else if (dirMovimento.x > 0 && flip)
        {
            transformModel.Rotate(Vector3.up * 180);
            flip = false;
        }


        Vector3 movimentoFinal = velocidadePlanarAtual + Vector3.up * velocidadeVertical;
        controller.Move(movimentoFinal * Time.deltaTime); // Move o personagem, detectando colisões

        anim.SetBool("NoChao", noChao);
        anim.SetFloat("VelH", Mathf.Abs(dirMovimento.x));
    }
}
