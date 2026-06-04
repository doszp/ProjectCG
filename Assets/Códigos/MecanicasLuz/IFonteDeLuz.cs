using UnityEngine;

public interface IFonteDeLuz
{
    public float IntensidadeLuz { get; }    
    public Transform TransformDaFonte { get; }
    public Fogueira? FogueiraRelacionada { get; }    
}
