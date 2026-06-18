using UnityEngine;
using UnityEngine.InputSystem;

public class Alavanca : MonoBehaviour, IInteragivel
{
    [SerializeField] ObjetoMovel plataforma;

    [SerializeField] Transform parteQueGira;
    [SerializeField] float angulo = 50f;
    [SerializeField] float velAnimacao = 5f;

    [SerializeField] bool ativada = false;

    [SerializeField] private Vector3 interagivelLabelOffset;

    Quaternion rotInicial; // é oq a unity usa p guardar rotacao
    Quaternion rotFinal;
    public Vector3 InteragivelLabelOffset => interagivelLabelOffset;

    public bool Interagivel(InteracaoJogador acionador) => !ativada;

    Transform IInteragivel.TransformInteragivel => this.transform;

    public Transform TransformDaFonte => transform;

    void Start() 
    {
        rotInicial = parteQueGira.localRotation;
        rotFinal = rotInicial * Quaternion.Euler(0, 0, angulo);
    }

    void Update()
    {

        if (ativada)
        {
            parteQueGira.localRotation = Quaternion.Lerp(parteQueGira.localRotation, rotFinal, velAnimacao * Time.deltaTime);
        }
    }

    public void Interagir(InteracaoJogador acionador)
    {
        if (!ativada)
        {
            ativada = true;
            plataforma.Mover();
        }

        acionador.FimDeInteração();
    }
}
