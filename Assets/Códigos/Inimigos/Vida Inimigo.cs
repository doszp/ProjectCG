using UnityEngine;
using UnityEngine.Events; // Permite criar eventos visuais no Inspector

public class VidaInimiga : MonoBehaviour, ITomoDano
{
    [SerializeField] private float vidaMaxima = 100;
    private float vidaAtual;

    [Header("Eventos")]
    public UnityEvent aoTomarDano;
    public UnityEvent aoMorrer;

    private void Start()
    {
        vidaAtual = vidaMaxima;
    }

    public float AplicarImpacto(float quantiaDeDano)
    {
        vidaAtual -= quantiaDeDano;

        // Dispara tudo que você ligar no Inspector neste evento
        aoTomarDano?.Invoke();

        if (vidaAtual <= 0)
        {
            Morrer();
        }
        return 0;
    }

    public float AplicarDano(float quantiaDeDano)
    {
        return 0;
    }

    private void Morrer()
    {
        // Dispara tudo que você ligar no Inspector neste evento
        aoMorrer?.Invoke();

        // Destrói o objeto genérico por padrão
        Destroy(gameObject);
    }
}