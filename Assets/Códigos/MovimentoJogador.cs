using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentoJogador : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    InputAction inputMover;
    InputAction inputPular;
    Vector2 dirMovimento;
    [SerializeField] float rapidez = 5f;
    [SerializeField] float gravidade = 10f;
    Vector3 velocidade;
    float velocidadeVertical = 0;
    [SerializeField] float forçaPulo = 5f;
    bool noChao = false;
    bool jaPulou = false;
    
    void Start()
    {
        inputMover = InputSystem.actions.FindAction("Move");
        inputPular = InputSystem.actions.FindAction("Jump");
    }
    
    void Update()
    {
        dirMovimento = inputMover.ReadValue<Vector2>();

        Vector3 caixaPe = new(controller.bounds.extents.x, 0.001f, controller.bounds.extents.z);
        noChao = Physics.BoxCast(controller.bounds.center, caixaPe, Vector3.down, out RaycastHit hitInfo, Quaternion.identity, controller.bounds.extents.y + 0.1f);

        if (noChao)
        {
            velocidadeVertical = 0;
            jaPulou = false;
        }
        else
        {
            velocidadeVertical -= gravidade * Time.deltaTime;
        }

        if (inputPular.WasPressedThisFrame() && !jaPulou)
        {
            velocidadeVertical += 1f * forçaPulo;
            jaPulou = true;
        }

        velocidade.x = dirMovimento.x;
        
        controller.Move((velocidade.normalized * rapidez + Vector3.up * velocidadeVertical) * Time.deltaTime);

    }
}
