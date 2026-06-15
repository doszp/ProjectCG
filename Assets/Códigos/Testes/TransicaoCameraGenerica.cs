using UnityEngine;
using UnityEngine.Events;

public class TransicaoCameraGenerica : MonoBehaviour
{
    [Header("Configuração de Câmeras")]
    [SerializeField] private GameObject cameraAtual;  // camera principal 
    [SerializeField] private GameObject cameraNova;   // camera para onde vai o foco 

    [Header("Configuração de Tempo")]
    [SerializeField] private float duracaoTransicao = 2.0f;
    [SerializeField] private bool retornarParaCameraAtual = true;

    [Header("Eventos Customizados")]
    public UnityEvent aoIniciarTransicao;
    public UnityEvent aoFinalizarTransicao;

    public void IniciarTransicao()
    {
        aoIniciarTransicao?.Invoke();

        // troca as cameras
        if (cameraAtual != null && cameraNova != null)
        {
            cameraAtual.SetActive(false);
            cameraNova.SetActive(true);
        }

        Invoke(nameof(FinalizarTransicao), duracaoTransicao);
    }

    private void FinalizarTransicao()
    {
        if (retornarParaCameraAtual && cameraAtual != null && cameraNova != null)
        {
            cameraNova.SetActive(false);
            cameraAtual.SetActive(true);
        }

        // executa acoes finais 
        aoFinalizarTransicao?.Invoke();
    }
}