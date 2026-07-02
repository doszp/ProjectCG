using UnityEngine;

public class AreaElevador : MonoBehaviour
{
    [SerializeField] public SalaBoss sala;
    [SerializeField] public Transform elevA;
    [SerializeField] public Transform elevB;


    void Start()
    {
        if (sala == null)
            sala = GetComponentInParent<SalaBoss>();
        if (elevA == null)
            elevA = transform.Find("Elevador A");
        if (elevB == null)
            elevB = transform.Find("Elevador B");
    }

    private void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            float distElevA = Vector3.Distance(elevA.position, outro.transform.position);
            float distElevB = Vector3.Distance(elevB.position, outro.transform.position);

            if(distElevA < distElevB)
            {
                sala.Avistado(elevA);
            }
            else
            {
                sala.Avistado(elevB);
            }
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
