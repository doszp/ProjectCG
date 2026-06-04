using UnityEngine;

public class Fogueira : MonoBehaviour, IInteragivel
{
    [SerializeField] private Vector3 interagivelLabelOffset;
    public Vector3 InteragivelLabelOffset => interagivelLabelOffset;

    Transform IInteragivel.TransformInteragivel => this.transform;    

    [SerializeField] private GameObject luzFogueira;

    private bool acesa = false;

    public void Interagir(InteracaoJogador acionador)
    {
        acesa = true;
        luzFogueira.SetActive(true);

        // TODO: Setar checkpoint

        acionador.FimDeInteração();
    }


}
