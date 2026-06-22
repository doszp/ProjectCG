using UnityEngine;

public class TochaJogador : MonoBehaviour
{

    [SerializeField] Transform transfomLuz;
    [SerializeField] Rigidbody rbLuz;    

    [SerializeField] Transform posPadrão;    

    void Update()
    {        
        rbLuz.linearVelocity = posPadrão.position - rbLuz.position; 
    }        
}
