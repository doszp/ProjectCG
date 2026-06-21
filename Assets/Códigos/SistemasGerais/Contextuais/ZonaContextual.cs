using UnityEngine;

public class ZonaContextual : MonoBehaviour
{
    [SerializeField] MensagemContextual contextual;
    [SerializeField] Transform TextPosition;
    [SerializeField] [TextArea] string MessageText = "Texto Contextual";
    [SerializeField] bool AtivaçãoÚnica = true;

    [SerializeField] float FadeInSpeed = 1.2f;
    [SerializeField] float FadeOutSpeed = 1.5f;

    [SerializeField] bool usarTeclaEsquerda = false;
    [SerializeField] string teclaEsquerdaText;
    [SerializeField] bool usarTeclaDireita = false;
    [SerializeField] string teclaDireitaText;

    bool jaAtivado = false;

    private void Awake()
    {
        if (contextual == null)
        {
            Debug.LogError("ERRO CRÍTICO: Zona Contextual não tem referência ao Contextual, tentando encontrar pra prosseguir", this);
            contextual = FindAnyObjectByType<MensagemContextual>();
        }

        if (TextPosition == null)
        {
            Debug.LogError("ERRO: Não encontrado transform de offset de posição; Usando posição da zona contextual", this);
            TextPosition = transform;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (AtivaçãoÚnica && jaAtivado)
                return;            

            MensagemContextual.ContextualSpecs specs = new();
            specs.useRightButton = usarTeclaDireita;
            specs.useLeftButton = usarTeclaEsquerda;
            specs.leftButtonKeyText = teclaEsquerdaText;
            specs.rightButtonKeyText = teclaDireitaText;

            contextual.SetSpeeds(FadeInSpeed, FadeOutSpeed);

            contextual.Show(TextPosition.position, MessageText, specs);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (AtivaçãoÚnica && jaAtivado)
                return;

            jaAtivado = true;
            contextual.Hide();
        }
    }
}
