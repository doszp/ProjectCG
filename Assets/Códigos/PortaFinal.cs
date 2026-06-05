using UnityEngine;
using UnityEngine.InputSystem;

public class PortaFinal : MonoBehaviour
{
    [Header("Configurações de Interação")]
    [SerializeField] private bool playerPerto = false;

    [Header("Interface de Transição")]
    // Arraste a 'TelaTransicao' (imagem preta) para cá no Inspector
    [SerializeField] private GameObject painelTransicaoUI;

    void Start()
    {
        // Garante que a tela comece desligada quando o jogo iniciar
        if (painelTransicaoUI != null)
        {
            painelTransicaoUI.SetActive(false);
        }
    }

    void Update()
    {
        // Se o jogador estiver perto da porta e apertar F
        if (playerPerto && Keyboard.current.fKey.wasPressedThisFrame)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                InventarioJogador inventario = player.GetComponent<InventarioJogador>();

                if (inventario != null)
                {
                    if (inventario.temChaveProximaFase)
                    {
                        Debug.Log("Chave aceita! Ativando transição de fase...");

                        // Liga a tela preta com a mensagem na tela do jogador!
                        if (painelTransicaoUI != null)
                        {
                            painelTransicaoUI.SetActive(true);
                        }

                        // Opcional: Faz a porta 3D sumir já que ela "abriu"
                        gameObject.SetActive(false);
                    }
                    else
                    {
                        Debug.LogWarning("A porta está trancada! Você precisa da chave do Boss.");
                    }
                }
            }
        }
    }

    void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            playerPerto = true;
            Debug.Log("Perto da porta! Aperte F para usar a chave.");
        }
    }

    void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            playerPerto = false;
        }
    }
}