using System.Collections;
using UnityEngine;

public class BauAtivador : MonoBehaviour, IInteragivel
{    
    [SerializeField] private PortaAtivavel target;
    [SerializeField] private Vector3 labelOffset;
    [SerializeField] private ControladorJogadorNivel1 controladorJogador;
    [SerializeField] private Vector3 anguloFinal;
    [SerializeField] private Transform Tampa;

    private bool aberto = false;

    Transform IInteragivel.TransformInteragivel => transform;

    Vector3 IInteragivel.InteragivelLabelOffset => labelOffset;

    void IInteragivel.Interagir(InteracaoJogador acionador)
    {
        aberto = true;

        controladorJogador.EspadaObtida();
        target.Ativar();

        StartCoroutine(animação());

        acionador.FimDeInteração();
    }

    bool IInteragivel.Interagivel(InteracaoJogador acionador) => !aberto;    


    IEnumerator animação()
    {
        float t = 0;
        t += Time.deltaTime;

        while (t < 0.8)
        {
            Tampa.rotation = Quaternion.Euler(Mathf.Lerp(0, anguloFinal.x, t / 0.8f), 0, 0);
            yield return null;
        }
    }
}
