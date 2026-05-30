using UnityEngine;

public class ChaveColetavel : MonoBehaviour
{
    void OnTriggerEnter(Collider outro)
    {
        // Verifica se quem encostou na chave foi o jogador
        if (outro.CompareTag("Player"))
        {
            //tenta encontrar script InventarioJogador no objeto encostado
            InventarioJogador inventario = outro.GetComponent<InventarioJogador>();

            if (inventario != null)
            {
                inventario.GanharChaveFase(); 
                Destroy(gameObject); //chave some do chão e vai para o inventário
            }
        }
    }
}