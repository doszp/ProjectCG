using UnityEngine;

public class ControladorDanoLuz : MonoBehaviour
{
    [SerializeField] private float danoPorSegundo = 10f;
    [SerializeField] private float tempoAteDano = 0.4f;
    [SerializeField] private ControladorTochaJogador ControladorTochaJogador;
    [SerializeField] private VidaPersonagem ControladorVidaJogador;

    private bool jogadorDentroDaLuz = false;
    private float timerDano = 0f;

    private void Update()
    {
        if (!jogadorDentroDaLuz && !ControladorTochaJogador.TochaAtiva)
        {
            timerDano += Time.deltaTime;

            if (timerDano >= tempoAteDano)
            {                
                ControladorVidaJogador.AplicarDano(danoPorSegundo * Time.deltaTime);                
            }            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IFonteDeLuz fonteLuz))
        {
            jogadorDentroDaLuz = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out IFonteDeLuz fonteLuz))
        {
            jogadorDentroDaLuz = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out IFonteDeLuz fonteLuz))
        {
            jogadorDentroDaLuz = false;
        }
    }

}
