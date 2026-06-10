using UnityEngine;

public interface IFonteDeLuz
{
    public float IntensidadeLuzMecanica { get; }    
    public Transform TransformDaFonte { get; }
    public Fogueira? FogueiraRelacionada { get; }    

    public bool DeFogueira => FogueiraRelacionada != null;
}
