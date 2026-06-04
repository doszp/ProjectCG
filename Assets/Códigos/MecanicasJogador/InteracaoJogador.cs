using UnityEngine;
using UnityEngine.InputSystem;

public class InteracaoJogador : MonoBehaviour
{
    InputAction InteraçãoInput;

    Collider AreaDeInteraçãoAtual;
    IInteragivel InteragivelAtual;

    private void Awake()
    {
        InteraçãoInput = InputSystem.actions.FindAction("Interagir");
    }

    public void Update()
    {
        if (InteraçãoInput.WasPressedThisFrame() && AreaDeInteraçãoAtual != null)
        {
            ExecutarInteração();
        }
    }

    // Quando o jogador decide interagir com um Interagível
    private void ExecutarInteração()
    {
        InteragivelAtual?.Interagir(this);
    }

    // Quando o Interagível avisa que aquela interação acabou ou que não é mais possível interagir 
    public void FimDeInteração()
    {

    }

    // Usado como um feedback visual que o jogador pode interagir com um interágível
    private void SetarInteraçãoUI()
    {

    }

    // Usado como um feedback visual que o jogador não pode mais interagir com um interágível
    private void RemoverInteraçãoUI()
    {

    }


    private void OnTriggerEnter(Collider other)
    {
        other.transform.TryGetComponent<IInteragivel>(out IInteragivel interagivel);

        if (interagivel != null)
        {
            AreaDeInteraçãoAtual = other;
            InteragivelAtual = interagivel;
            SetarInteraçãoUI();

            Debug.Log("Entrou na área de interação de um interagível");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        other.transform.TryGetComponent<IInteragivel>(out IInteragivel interagivel);

        if (interagivel != null && interagivel == InteragivelAtual)
        {
            AreaDeInteraçãoAtual = null;
            InteragivelAtual = null;
            RemoverInteraçãoUI();

            Debug.Log("Saiu da área de interação de um interagível");
        }
    }

}
