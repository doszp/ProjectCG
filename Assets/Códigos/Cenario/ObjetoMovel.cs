using UnityEngine;

public class ObjetoMovel : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [Tooltip("Quanto este objeto vai se mover? Ex: X=0, Y=5, Z=0 para subir 5 metros.")]
    public Vector3 deslocamento;
    public float velocidade = 3f;

    private Vector3 posicaoInicial;
    private Vector3 posicaoFinal;
    private Vector3 alvoAtual;

    void Start()
    {
        // Salva a posição original do objeto (onde ele foi colocado na cena)
        posicaoInicial = transform.position;
        // Calcula a posição final baseada no deslocamento desejado
        posicaoFinal = posicaoInicial + deslocamento;

        // O objeto começa querendo ficar na sua posição inicial
        alvoAtual = posicaoInicial;
    }

    void Update()
    {
        
        transform.position = Vector3.MoveTowards(transform.position, alvoAtual, velocidade * Time.deltaTime);
    }

    
    public void Mover()
    {
        
        if (alvoAtual == posicaoInicial)
        {
            alvoAtual = posicaoFinal;
        }
        else
        {
            alvoAtual = posicaoInicial;
        }
    }

    // Quando algo tocar na plataforma
    private void OnCollisionEnter(Collision collision)
    {
        // Se o objeto que tocou tiver um Rigidbody (como a sua caixa ou o jogador)
        if (collision.gameObject.GetComponent<Rigidbody>() != null)
        {
            // Torna esse objeto filho da plataforma
            collision.transform.SetParent(transform);
        }
    }

    // Quando o objeto deixar de tocar na plataforma
    private void OnCollisionExit(Collision collision)
    {
        // Se for o mesmo tipo de objeto
        if (collision.gameObject.GetComponent<Rigidbody>() != null)
        {
            // Retira a relação, ele deixa de ser filho (voltando ao normal)
            collision.transform.SetParent(null);
        }
    }
}
