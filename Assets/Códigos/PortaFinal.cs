using UnityEngine;
using UnityEngine.InputSystem;

public class PortaFinal : MonoBehaviour
{
    [SerializeField] bool playerPerto = false;

    void Update()
    {
        // Se o player estiver perto e apertar F
        if (playerPerto && Keyboard.current.fKey.wasPressedThisFrame)
        {
            // Busca o jogador para olhar o inventário dele
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            InventarioJogador inventario = player.GetComponent<InventarioJogador>();

            if (inventario != null && inventario.temChaveProximaFase)
            {
                Debug.Log("Abrindo porta para a segunda fase!");
                // Aqui você pode tocar uma animação ou apenas sumir com a porta
                gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("Você ainda não tem a chave do Boss!");
            }
        }
    }

    void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player")) playerPerto = true;
    }

    void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player")) playerPerto = false;
    }
}