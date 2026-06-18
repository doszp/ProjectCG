using UnityEngine;

public class ObterTocha : MonoBehaviour, IInteragivel
{
    [SerializeField] Vector3 labelOffset;
    [SerializeField] ControladorJogadorNivel1 ControladorJogadorNivel1;
    public bool tochaObtida = false;

    public bool Interagivel(InteracaoJogador acionador) => !tochaObtida;    
    public Vector3 InteragivelLabelOffset => labelOffset;

    Transform IInteragivel.TransformInteragivel => transform;

    public void Interagir(InteracaoJogador acionador)
    {
        // TODO: Adicionar uma animação de obter a tocha
        ControladorJogadorNivel1.TochaObtida();

        acionador.FimDeInteração();

        tochaObtida = true;
        gameObject.SetActive(false);        
    }
}
