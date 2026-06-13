using UnityEngine;
using UnityEngine.Events;

public class AlavancaTeste : MonoBehaviour, IInteragivel
{
    [Header("Eventos de Ativação")]
    [SerializeField] private UnityEvent aoAtivar;

    [Header("Configurações Visuais")]
    [SerializeField] private Transform parteQueGira;
    [SerializeField] private float angulo = 50f;
    [SerializeField] private float velAnimacao = 5f;

    [Header("Estado")]
    [SerializeField] private bool ativada = false;
    [SerializeField] private bool playerPerto = false; 

    [Header("Configurações da Interface")]
    [SerializeField] private Vector3 interagivelLabelOffset;

    private Quaternion rotInicial;
    private Quaternion rotFinal;

    public Vector3 InteragivelLabelOffset => interagivelLabelOffset;

    //interage se nao estiver ativada e jogador esta perto
    public bool Interagivel => !ativada;

    Transform IInteragivel.TransformInteragivel => this.transform;
    public Transform TransformDaFonte => transform;

    void Start()
    {
        if (parteQueGira != null)
        {
            rotInicial = parteQueGira.localRotation;
            rotFinal = rotInicial * Quaternion.Euler(0, 0, angulo);
        }
    }

    void Update()
    {
        if (ativada && parteQueGira != null)
        {
            parteQueGira.localRotation = Quaternion.Lerp(parteQueGira.localRotation, rotFinal, velAnimacao * Time.deltaTime);
        }
    }

    public void Interagir(InteracaoJogador acionador)
    {
        // Só funciona se o jogador estiver dentro do colisor verde
        if (!ativada && playerPerto)
        {
            ativada = true;

            if (aoAtivar != null)
            {
                aoAtivar.Invoke();
            }
        }

        if (acionador != null)
        {
            acionador.FimDeInteração();
        }
    }

    void OnTriggerEnter(Collider quemBateu)
    {
        if (quemBateu.CompareTag("Player"))
        {
            playerPerto = true;
        }
    }

    void OnTriggerExit(Collider quemSaiu)
    {
        if (quemSaiu.CompareTag("Player"))
        {
            playerPerto = false;
        }
    }
}