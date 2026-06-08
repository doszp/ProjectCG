using UnityEngine;

public class Fogueira : MonoBehaviour, IInteragivel, IFonteDeLuz
{
    [SerializeField] private GameObject luzFogueira;
    [SerializeField] private float IntensidadeLuzParaMecanica; // A intensidade de luz que a fogueira tem para os cálcuos de desaparecimentos de plataformas, atordoamento de inimigos, etc.

    [SerializeField] private Checkpoint checkpointRelacionado; // Qual o checkpoint que essa fogueira está bindada

    private bool acesa = false;
    public bool Acesa => acesa;

    [SerializeField] private Vector3 interagivelLabelOffset;
    public Vector3 InteragivelLabelOffset => interagivelLabelOffset;
    public bool Interagivel => !acesa; // A fogueira só é interagível se não estiver acesa

    Transform IInteragivel.TransformInteragivel => this.transform;

    public float IntensidadeLuz => IntensidadeLuzParaMecanica;
    public Transform TransformDaFonte => transform;
    public Fogueira FogueiraRelacionada => this;

    public void Interagir(InteracaoJogador acionador)
    {
        acesa = true;
        luzFogueira.SetActive(true);

        checkpointRelacionado.SetAsCheckpoint();

        acionador.FimDeInteração();
    }


}
