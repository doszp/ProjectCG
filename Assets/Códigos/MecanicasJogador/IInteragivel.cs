using UnityEngine;

public interface IInteragivel
{
    protected Transform TransformInteragivel { get; }
    public Vector3 InteragivelLabelOffset { get; }

    public abstract void Interagir(InteracaoJogador acionador);
}
