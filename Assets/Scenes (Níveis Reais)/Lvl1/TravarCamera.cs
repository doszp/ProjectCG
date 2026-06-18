using UnityEngine;

public class TravarCamera : MonoBehaviour
{
    [SerializeField] private Camera camJogador;
    [SerializeField] private GameObject posTravar;
    [SerializeField] private MovimentoCamera movimentoCamera;
    private bool camTravada = false;


    private void Update()
    {
        if (!camTravada)
            return;

        camJogador.transform.position = Vector3.Lerp(camJogador.transform.position, posTravar.transform.position + movimentoCamera.OffsetCamera, Time.deltaTime);        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            camTravada = true;
            movimentoCamera.seguindo = false;
        }            
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            camTravada = false;
            movimentoCamera.seguindo = true;
            movimentoCamera.AplicarPosiçãoCamera();
        }            
    }

}
