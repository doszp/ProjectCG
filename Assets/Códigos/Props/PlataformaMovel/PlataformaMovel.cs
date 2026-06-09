using UnityEngine;

public class PlataformaMovel : MonoBehaviour
{
    [SerializeField] Transform modeloPlataforma;    
    [SerializeField] Transform pontoA;
    [SerializeField] Transform pontoB;
    [SerializeField] float rapidez = 2f;
    [SerializeField] float tempoDeEsperaMs = 2000f;
    
    EstadoPlataforma estadoAtual = EstadoPlataforma.EsperandoEmA;
    private Vector3 posPlataforma;
    private Vector3 velocidade = Vector3.zero;    
    public Vector3 VelocidadeAtual => velocidade;
    private float timerAtual = 0f;    

    private void Awake()
    {
        estadoAtual = EstadoPlataforma.EsperandoEmA;
        posPlataforma = pontoA.position;
        modeloPlataforma.position = posPlataforma;
        velocidade = Vector3.zero;
        timerAtual = 0f;
    }
    
    void Update()
    {
        Vector3 distance;
        switch(estadoAtual)
        {
            case EstadoPlataforma.EsperandoEmA:
                velocidade = Vector3.zero;

                timerAtual += Time.deltaTime * 1000f;

                if (timerAtual >= tempoDeEsperaMs)
                {
                    estadoAtual = EstadoPlataforma.IndoParaB;
                    timerAtual = 0f;
                }

                break;            
            case EstadoPlataforma.EsperandoEmB:
                velocidade = Vector3.zero;

                timerAtual += Time.deltaTime * 1000f;

                if (timerAtual >= tempoDeEsperaMs)
                {
                    estadoAtual = EstadoPlataforma.IndoParaA;
                    timerAtual = 0f;
                }

                break;
            case EstadoPlataforma.IndoParaA:
                distance = pontoA.position - modeloPlataforma.position;
                velocidade = distance.normalized * rapidez;

                posPlataforma += velocidade * Time.deltaTime;

                if (Vector3.Distance(pontoA.position, modeloPlataforma.position) <= 1e-3)
                {
                    estadoAtual = EstadoPlataforma.EsperandoEmA;
                    timerAtual = 0f;
                    posPlataforma = pontoA.position;
                }                

                break;
            case EstadoPlataforma.IndoParaB:
                distance = pontoB.position - modeloPlataforma.position;
                velocidade = distance.normalized * rapidez;

                posPlataforma += velocidade * Time.deltaTime;

                if (Vector3.Distance(pontoB.position, modeloPlataforma.position) <= 1e-3)
                {
                    estadoAtual = EstadoPlataforma.EsperandoEmB;
                    timerAtual = 0f;
                    posPlataforma = pontoB.position;
                }

                break;
        }
        
        modeloPlataforma.position = posPlataforma;
    }

    private enum EstadoPlataforma
    {
        EsperandoEmA,
        IndoParaB,
        EsperandoEmB,
        IndoParaA
    }
}
