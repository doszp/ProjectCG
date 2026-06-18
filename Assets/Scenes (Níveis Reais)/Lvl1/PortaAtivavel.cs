using System.Collections;
using UnityEngine;

public class PortaAtivavel : MonoBehaviour, IInteragivel
{
    private bool ativada = false;
    private bool aberta = false;

    [SerializeField] private Vector3 label;
    [SerializeField] private Vector3 rotFinalEuler;
    [SerializeField] private Transform porta;

    Transform IInteragivel.TransformInteragivel => transform;

    Vector3 IInteragivel.InteragivelLabelOffset => label;

    public void Ativar()
    {
        ativada = true;
    }

    void IInteragivel.Interagir(InteracaoJogador acionador)
    {
        aberta = true;

        porta.gameObject.SetActive(false);

        acionador.FimDeInteração();
    }

    bool IInteragivel.Interagivel(InteracaoJogador acionador) => ativada && !aberta;        
}
