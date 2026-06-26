using UnityEngine;
using System.Collections;

public class VidaPersonagem : MonoBehaviour, ITomoDano
{
    public float vidaMaxima = 100f;
    private float vidaAtual;

    public ControladorBarraDeVida barraVidaUI;

    [SerializeField] private GameManager gameManager;
    [SerializeField] MovimentoCamera cameraJogador;

    private Animator anim;
    private CharacterController controller;
    private bool estaMorto = false;
    public bool EstaMorto => estaMorto;

    private void Awake()
    {
        GameManager.SetGameManager(ref gameManager, this);
    }

    void Start()
    {
        vidaAtual = vidaMaxima;
        anim = GetComponentInChildren<Animator>();
        controller = GetComponent<CharacterController>();

        if (barraVidaUI != null)
        {
            barraVidaUI.AtualizarBarraVida(vidaAtual, vidaMaxima);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (estaMorto) 
            return;

        CausarDano obstaculo = hit.gameObject.GetComponent<CausarDano>();

        if (obstaculo != null)
        {
            ReceberDano(obstaculo.quantidadeDano);
        }
    }

    public float AplicarImpacto(float quantiaDeDano)
    {
        ReceberDano(quantiaDeDano);
        return quantiaDeDano;
    }

    public float AplicarDano(float quantiaDeDano)
    {
        ReceberDano(quantiaDeDano);
        return quantiaDeDano;
    }

    public void ReceberDano(float quantidadeDano)
    {
        if (estaMorto) 
            return;

        vidaAtual -= quantidadeDano;
        vidaAtual = Mathf.Clamp(vidaAtual, 0f, vidaMaxima);

        if (barraVidaUI != null)
        {
            barraVidaUI.AtualizarBarraVida(vidaAtual, vidaMaxima);
        }

        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    void Morrer()
    {
        StartCoroutine(RotinaMorte());
    }

    IEnumerator RotinaMorte()
    {
        estaMorto = true;

        //animação de morte ("Morrer")
        if (anim != null)
        {
            anim.SetBool("Morrendo", estaMorto);
        }

        Debug.Log("O personagem morreu! Esperando a animação de queda por 2 segundos...");

        // Desativa o controller temporariamente para permitir o teletransporte de posição
        if (controller != null)
            controller.enabled = false;

        //2 segundos travado no lugar enquanto a animação do Mixamo faz ele cair no chão
        yield return new WaitForSeconds(3f);

   
        if (gameManager.CheckpointAtual != null)
        {
            // Reseta para a animação de pé parado
            if (anim != null)
            {
                estaMorto = false;
                anim.SetBool("Morrendo", estaMorto);
                anim.Play("Idle", 0, 0f);
            }

            

            transform.position = gameManager.CheckpointAtual.SpawnPointPos;
            cameraJogador.AplicarPosiçãoCamera();

            // Reativa o controller para voltar a andar no checkpoint
            if (controller != null) 
                controller.enabled = true;

        }
        else
        {
            Debug.LogError("ERRO CRÍTICO: O jogador não tem spawnpoint para respawnar; ignorando respawn");
            yield break;
        }

        // Personagem curado, jogo recomeça
        vidaAtual = vidaMaxima;
        if (barraVidaUI != null)
        {
            barraVidaUI.AtualizarBarraVida(vidaAtual, vidaMaxima);
        }


    }
    
}