using UnityEngine;

public class DesapareceComLuz : MonoBehaviour
{
    [SerializeField] private Transform TransformAlvo;
    
    // Desaparecimento por fogueira direta
    [SerializeField] private Fogueira? AcionarComFogueiraEspecifica; // Se essa fogueira estiver acionada, esse objeto desaparece

    // Desaparecimento por luzes/raycasts
    [SerializeField] private float IntensidadeLuzParaDesaparecer; // A intensidade de luz a partir da qual esse objeto desaparece
    [SerializeField] private bool DesaparecimentoComFogueira; // Se esse objeto só deve desaparecer com a luz de uma fogueira

    public void Update()
    {        
        if (AcionarComFogueiraEspecifica != null && AcionarComFogueiraEspecifica.Acesa)
        {
            Desaparecer();
        }     
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Entrei em um trigger: {other.name}");
        if (other.TryGetComponent(out IFonteDeLuz fonteDeLuz))
        {
            Debug.Log($"Entrei em uma fonte de luz: {other.name}");
            if (IntensidadeLuzParaDesaparecer <= fonteDeLuz.IntensidadeLuzMecanica && (!DesaparecimentoComFogueira || (DesaparecimentoComFogueira && fonteDeLuz.DeFogueira)))
            {
                Desaparecer();
            }
        }
    }

    private void Desaparecer()
    {
        // TODO: Colocar uma animação no desaparecimento, ou algo do tipo
        TransformAlvo.gameObject.SetActive(false);
    }

}
