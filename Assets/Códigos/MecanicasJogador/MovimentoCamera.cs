using UnityEngine;

public class MovimentoCamera : MonoBehaviour
{
    [SerializeField] GameObject jogador;
    [SerializeField] MovimentoJogador movimentaçãoJogador;
    [SerializeField] Transform cameraTransform;

    [SerializeField] float distanciaMaxCamera = 3.5f;    

    [SerializeField] Vector3 offsetCamera = Vector3.zero; // A distância "natural" padrão da câmera em relação ao jogador
    public Vector3 OffsetCamera => offsetCamera;
    
    Vector3 posCameraAtual = Vector3.zero;
    public bool seguindo = true;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = transform; // Se a câmera não for atribuída, usar o próprio transform do objeto como câmera.

        posCameraAtual = jogador.transform.position;
    }

    void Update()
    {
        // A posição do jogador e da câmera (ignorando a coordenada z fixa)
        if (seguindo == false)
            return;

        Vector3 posJogador = new(jogador.transform.position.x, jogador.transform.position.y, 0);        

        float distanciaJogadorCamera = Vector3.Distance(posCameraAtual, posJogador);

        if (distanciaJogadorCamera > distanciaMaxCamera)
        {
            Vector3 proxPos = Vector3.MoveTowards(posCameraAtual, posJogador, movimentaçãoJogador.RapidezAtual * Time.deltaTime);
            Vector3 posCamMov = new(proxPos.x, proxPos.y, 0);
            posCameraAtual = posCamMov; // Mantém a coordenada z da câmera inalterada
        }

        cameraTransform.position = posCameraAtual + offsetCamera;
    }

    [ContextMenu("Aplicar Posição da Câmera")]
    public void AplicarPosiçãoCamera()
    {
        posCameraAtual = jogador.transform.position;
        cameraTransform.position = posCameraAtual + offsetCamera;
    }

    [ContextMenu("Definir Offset da Câmera")]
    public void DefinirOffsetCamera()
    {
        offsetCamera = cameraTransform.transform.position - jogador.transform.position;
        posCameraAtual = jogador.transform.position;
    }
}
