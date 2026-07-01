using UnityEngine;

public class DesativarTocha : MonoBehaviour
{
    [SerializeField] private ControladorTochaJogador ControladorTochaJogador;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            ControladorTochaJogador.DesativarTochaAleatoriamente = true;
        }
    }

}
