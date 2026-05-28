using UnityEngine;
using System.Collections;

public class VidaPersonagem : MonoBehaviour
{
    public float vidaMaxima = 100f;
    private float vidaAtual;

    public ControladorBarraVida barraVidaUI;

    [Header("Configurações de Renascimento")]
    [Tooltip("Arraste o objeto PontoSpawn aqui no Inspector do Unity")]
    public Transform pontoDeSpawn;

    private Animator anim;
    private CharacterController controller;
    private bool estaMorto = false;

    void Start()
    {
        vidaAtual = vidaMaxima;
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();

        if (barraVidaUI != null)
        {
            barraVidaUI.AtualizarBarraVida(vidaAtual, vidaMaxima);
        }
    }

    //jogador detecta o objeto que causa dano 
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (estaMorto) return; // Se já morreu, ignora novos danos enquanto cai

        CausarDano obstaculo = hit.gameObject.GetComponent<CausarDano>();

        if (obstaculo != null)
        {
            ReceberDano(obstaculo.quantidadeDano);
        }
    }

    public void ReceberDano(float quantidadeDano)
    {
        if (estaMorto) return;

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

        //animação morte 
        if (anim != null)
        {
            anim.SetTrigger("Morrer");
        }

        Debug.Log("O personagem morreu! Segurando no chão por 2 segundos...");

        //jogo espera 2 segundos com o boneco caído no chão
        yield return new WaitForSeconds(2f);

        //2 segundos, desativa o controle e faz o teletransporte
        if (pontoDeSpawn != null)
        {
            if (controller != null) controller.enabled = false;

            transform.position = pontoDeSpawn.position;

            if (controller != null) controller.enabled = true;
        }

        //personagem curado, jogo recomeça
        vidaAtual = vidaMaxima;
        if (barraVidaUI != null)
        {
            barraVidaUI.AtualizarBarraVida(vidaAtual, vidaMaxima);
        }

        estaMorto = false;
    }
}