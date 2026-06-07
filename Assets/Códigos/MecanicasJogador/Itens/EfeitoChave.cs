using UnityEngine;

public class EfeitoChave : MonoBehaviour
{
    [Header("Configurações de Flutuação")]
    [SerializeField] float velocidadeFlutuar = 2.5f; 
    [SerializeField] float amplitudeFlutuar = 0.15f; 

    private float deslocamentoYInicial;

    void Start()
    {
        //altura inicial 
        deslocamentoYInicial = transform.localPosition.y;
    }

    void Update()
    {
        //chave flutua suavemente 
        float novaY = deslocamentoYInicial + Mathf.Sin(Time.time * velocidadeFlutuar) * amplitudeFlutuar;
        transform.localPosition = new Vector3(transform.localPosition.x, novaY, transform.localPosition.z);
    }
}