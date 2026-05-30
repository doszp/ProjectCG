using UnityEngine;
using UnityEngine.InputSystem;

public class ChaveColetavel : MonoBehaviour
{
    [Header("Configurações de Interação")]
    [SerializeField] private bool jogadorPerto = false;

    void Update()
    {
        //se o jogador estiver dentro do campo da chave e apertar a tecla F
        if (jogadorPerto && Keyboard.current.fKey.wasPressedThisFrame)
        {
            //busca o jogador na cena para acessar o inventário dele
            GameObject jogador = GameObject.FindGameObjectWithTag("Player");

            if (jogador != null)
            {
                InventarioJogador inventario = jogador.GetComponent<InventarioJogador>();

                if (inventario != null)
                {
                    inventario.GanharChaveFase();

                    Debug.Log("Chave coletada com sucesso pressionando F!");

                    Destroy(gameObject); //faz chave sumir do cenário
                }
            }
        }
    }

    //detecta que o jogador entrou na área da chave
    void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            jogadorPerto = true;
            Debug.Log("Você está em cima da chave! Aperte F para coletar.");
        }
    }

    //detecta que o jogador se afastou da chave
    void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            jogadorPerto = false;
        }
    }
}