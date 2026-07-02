using UnityEngine;

public class CausarDano : MonoBehaviour
{
    [SerializeField] public float dano = 50f;

    private void OnTriggerEnter(Collider other)
    {
        other.transform.TryGetComponent(out ITomoDano podeReceberDano);
        podeReceberDano?.AplicarImpacto(dano);
        
    }
}