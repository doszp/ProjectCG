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
            TransformAlvo.gameObject.SetActive(false);
        }

        // TODO: Implementar para desaparecer com colisores de luz, não só com fogueiras

    }

}
