using UnityEngine;
using UnityEngine.InputSystem;

public class InteracaoJogador : MonoBehaviour
{
    InputAction InteraçãoInput;

    Collider AreaDeInteraçãoAtual;
    IInteragivel InteragivelAtual;
    
    [SerializeField] MensagemContextual ContextUI;
    [SerializeField] MovimentoJogador controladorJogador;

    [SerializeField] float InteraçãoContextFadeInSpeed = 2.5f;
    [SerializeField] float InteraçãoContextFadeOutSpeed = 2.5f;


    public MovimentoJogador ControladorJogador => controladorJogador;

    private void Awake()
    {
        InteraçãoInput = InputSystem.actions.FindAction("Interagir");

        controladorJogador = transform.GetComponent<MovimentoJogador>();

        FimDeInteração(); // Garante que o UI de interação comece desativado, evitando bugs de aparecer o UI sem ter um Interagível por perto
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
        RemoverInteraçãoUI();
    }

    // Usado como um feedback visual que o jogador pode interagir com um interágível
    private void SetarInteraçãoUI(string Text)
    {
        ContextUI.SetSpeeds(InteraçãoContextFadeInSpeed, InteraçãoContextFadeOutSpeed);
        ContextUI.Show(InteragivelAtual.InteragivelLabelPosition, Text, "F");
    }

    // Usado como um feedback visual que o jogador não pode mais interagir com um interágível
    private void RemoverInteraçãoUI()
    {
        ContextUI.Hide();
    }


    private void OnTriggerEnter(Collider other)
    {
        other.transform.TryGetComponent<IInteragivel>(out IInteragivel interagivel);        

        if (interagivel != null && interagivel.Interagivel(this) == true && other is not SphereCollider)
        {           
            AreaDeInteraçãoAtual = other;
            InteragivelAtual = interagivel;
            SetarInteraçãoUI("Interagir");            
        }        
    }

    private void OnTriggerExit(Collider other)
    {
        other.transform.TryGetComponent<IInteragivel>(out IInteragivel interagivel);

        if (interagivel != null && interagivel == InteragivelAtual && other is not SphereCollider)
        {
            AreaDeInteraçãoAtual = null;
            InteragivelAtual = null;
            RemoverInteraçãoUI();            
        }
    }

}
