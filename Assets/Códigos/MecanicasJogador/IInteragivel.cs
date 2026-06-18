using UnityEngine;

public interface IInteragivel
{    
    protected Transform TransformInteragivel { get; }    
    public Vector3 InteragivelLabelOffset { get; }

    public Vector3 InteragivelPosition => TransformInteragivel.position;
    public Vector3 InteragivelLabelPosition => InteragivelPosition + InteragivelLabelOffset;
    

    public abstract void Interagir(InteracaoJogador acionador);
    public abstract bool Interagivel(InteracaoJogador acionador); // Determina se esse interagível é atualmente interagível ou não; Útil para casos onde o interagível pode estar presente mas não ser possível interagir com ele, como uma porta que só pode ser aberta depois de pegar a chave
}
