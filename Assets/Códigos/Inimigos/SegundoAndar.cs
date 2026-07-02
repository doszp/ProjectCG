using UnityEngine;

public class SegundoAndar : MonoBehaviour
{
    [SerializeField] SalaBoss sala;
    void Start()
    {
        if (sala == null)
            sala = GetComponentInParent<SalaBoss>();
    }

    private void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            // O alarme tocou! Avisa o zumbi e passa a posição do jogador
            sala.Avistado(transform);
        }
    }

    private void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            // O jogador fugiu da sala. Avisa o zumbi para voltar à patrulha.
            sala.Perdido();
        }
    }
}
