using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bau : MonoBehaviour , IInteragivel
{
    [SerializeField] InventarioJogador inventario;
    [SerializeField] List<ItemFichaBase> bauItens;

    [SerializeField] Transform tampa;
    [SerializeField] float aberturaGiro = 50;
    [SerializeField] float velAnimacao = 5f;

    [SerializeField] bool aberto = false;

    [SerializeField] private Vector3 interagivelLabelOffset;
    public Vector3 InteragivelLabelOffset => interagivelLabelOffset;
    public bool Interagivel(InteracaoJogador acionador) => !aberto;

    Quaternion rotInicial; // é oq a unity usa p guardar rotacao
    Quaternion rotFinal;

    Transform IInteragivel.TransformInteragivel => this.transform;
    public Transform TransformDaFonte => transform;

    void Start()
    {
        rotInicial = tampa.localRotation;
        rotFinal = rotInicial * Quaternion.Euler(0, aberturaGiro, 0);
    }

    void Update()
    {
        if (aberto)
        {
            tampa.localRotation = Quaternion.Lerp(tampa.localRotation, rotFinal, velAnimacao * Time.deltaTime);
        }
    }

    public void Interagir(InteracaoJogador acionador)
    {
        if (!aberto)
        {
            aberto = true;
            
            foreach (ItemFichaBase item in bauItens)
            {
                inventario.AddItem(item);
            }
        }

        acionador.FimDeInteração();
    }    

}

