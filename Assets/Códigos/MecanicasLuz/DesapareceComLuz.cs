using System.Collections;
using UnityEngine;

public class DesapareceComLuz : MonoBehaviour
{
    [SerializeField] private Transform TransformAlvo;
    
    // Desaparecimento por fogueira direta
    [SerializeField] private Fogueira? AcionarComFogueiraEspecifica; // Se essa fogueira estiver acionada, esse objeto desaparece

    // Desaparecimento por luzes/raycasts
    [SerializeField] private float IntensidadeLuzParaDesaparecer; // A intensidade de luz a partir da qual esse objeto desaparece
    [SerializeField] private bool DesaparecimentoComFogueira; // Se esse objeto só deve desaparecer com a luz de uma fogueira

    [SerializeField] private bool UsarAnimaçãoDesaparecer;
    [SerializeField] private float TempoParaDesaparecer;
    [SerializeField] private Renderer RendererAnimação;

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
        if (UsarAnimaçãoDesaparecer == false)
            TransformAlvo.gameObject.SetActive(false);
        else
            StartCoroutine(AnimaçãoDesaparecer());
    }

    IEnumerator AnimaçãoDesaparecer()
    {
        float timer = 0;
        float animProgress = 0;

        Renderer renderer = RendererAnimação;
        MaterialPropertyBlock propertyBlock = new();        

        while (timer < TempoParaDesaparecer)
        {
            timer += Time.deltaTime;
            animProgress = Mathf.Lerp(0, 1, timer / TempoParaDesaparecer);            

            propertyBlock.SetFloat("_ProgressoAnim", animProgress);
            renderer.SetPropertyBlock(propertyBlock);

            yield return null;
        }

        propertyBlock.SetFloat("_ProgressoAnim", 1);
        renderer.SetPropertyBlock(propertyBlock);

        TransformAlvo.gameObject.SetActive(false);

    }

}
