using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;

public class Boss : MonoBehaviour, ITomoDano
{
    [SerializeField] Transform player;

    [SerializeField] float velocidade = 4f;
    [SerializeField] float ataque = 20f;
    [SerializeField] float vida = 1000f;

    //adicionei para ele soltar a chave quando morrer
    [Header("Drops")]
    public GameObject prefabChave;

    //adicionei para mostrar a barra de vida do Boss 
    [Header("Interface do Boss")]
    [SerializeField] GameObject barraDeVidaUI;
    public float VidaAtual => vida;//adicionei ;)

    [SerializeField] float distanciaAtq = 3f;
    [SerializeField] float distanciaRadar = 30f;

    [SerializeField] float tempoEntreAtq = 2f;

    private float proximoAtq = 0f;

    private bool morto = false;
    private bool atacando = false; //botei pra ele parar de atacar correndo
    private int contadorAtq = 0; //contador pra ele usar o ataque mais forte depois de 3 ataques normais

    private Animator anim;

    private bool portaoAberto = false; //adicionei;)

    void Start()
    {
        anim = GetComponent<Animator>();

        //adicionei ;)
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.SetActive(false); //esconde a barra ao iniciar o jogo
        }

    }

    void Update()
    {

        if (!portaoAberto) return; //adicionei ;)

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            morrer();
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            receberDano(25);
        }

        if (vida <=0) return;
        if (morto) return;

        if (player == null) return;

        float distancia = Vector3.Distance(
            transform.position,
            player.position
        );

        // player fora do radar
        if (distancia > distanciaRadar)
        {
            anim.SetBool("Corre", false);
            return;
        }

        // player dentro do radar mas longe do ataque
        if (distancia > distanciaAtq)
        {
            if (morto) return;
            if (atacando) return;
            Vector3 destino = new Vector3(
                player.position.x,
                transform.position.y,
                player.position.z
            );

            Vector3 direcao = destino - transform.position;

            if (direcao != Vector3.zero)
            {
                transform.rotation =
                    Quaternion.LookRotation(direcao);
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                destino,
                velocidade * Time.deltaTime
            );

            anim.SetBool("Corre", true);
        }

        // player perto o suficiente pra atacar
        else if (!morto)
        { 
            anim.SetBool("Corre", false);

            atacar();
        }

     

    }


    public float AplicarImpacto(float quantiaDeDano)
    {
        receberDano(quantiaDeDano);
        return quantiaDeDano;
    }

    public float AplicarDano(float quantiaDeDano)
    {
        receberDano(quantiaDeDano);
        return quantiaDeDano;
    }


    //a alavanca/portão chamar para liberar o Boss, adicionei ;)
    public void ActivarBoss()
    {
        portaoAberto = true;
        Debug.Log("O portão abriu! O Boss acordou!");
        //faz a barra de vida aparecer quando o Boss for ativado
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.SetActive(true);
        }

        Debug.Log("Boss acordou e barra de vida ativada!");
    }

    private void atacar()
    {

        //Debug.Log("atacar chamado | morto = " + morto);

        if (morto) return;
        if (atacando) return;
        
        if (Time.time < proximoAtq) return;

        VidaPersonagem vidaPlayer =
            player.GetComponent<VidaPersonagem>();

        if (vidaPlayer != null)
        {
            atacando = true;

            anim.SetBool("Corre", false);
            anim.ResetTrigger("Morrer");

            if (vida >= 500)
            {
                anim.SetTrigger("Atacar2");

                vidaPlayer.ReceberDano(ataque);

                Invoke(nameof(terminarAtq), 1); //espera 2.3 segundos pra terminar o ataque (tempo da animação)
            }

            else
            {
                if(contadorAtq < 3)
                {
                    tempoEntreAtq = 1.5f;
                    anim.SetTrigger("Atacar2");
                    vidaPlayer.ReceberDano(ataque * 2f);
                    Invoke(nameof(terminarAtq), 1f); //espera 2.3 segundos pra terminar o ataque (tempo da animação)
                    contadorAtq++;
                }
                else
                {
                    anim.SetTrigger("Supremo");
                    vidaPlayer.ReceberDano(ataque * 5f);
                    Invoke(nameof(terminarAtq), 3f); //espera 1.5 segundos pra terminar o ataque (tempo da animação)
                    contadorAtq = 0;

                }

            }
            
            proximoAtq = Time.time + tempoEntreAtq;

            Debug.Log("Ataquei");
        }
    }

    private void terminarAtq()
    {
        if (morto) return;
        atacando = false;
    }

    public void receberDano(float ataquePlayer)
    {
        if (morto) return;

        vida -= ataquePlayer;

        Debug.Log("vida"+ vida);

        if(vida <= 0)
        {
            vida = 0;
            morrer();
            return;
        }
    }

    public void morrer()
    {

        morto = true;
        atacando = false;

        anim.SetBool("Corre", false);
        anim.ResetTrigger("Atacar");
        anim.SetTrigger("Morrer");

        //pra ele nao sair rolando quando morrer
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Collider col = GetComponent<Collider>();

        if (col != null)
        {
            col.enabled = false;
        }
        //adicionei;) chave brota chão onde boss morreu
        if (prefabChave != null)
        {
            Vector3 posicaoDrop = transform.position + new Vector3(0, 1.8f, 0);

            GameObject chaveClonada = Instantiate(prefabChave, posicaoDrop, prefabChave.transform.rotation);

            chaveClonada.transform.localScale = prefabChave.transform.localScale;

            Debug.Log("Boss derrotado! Chave flutuando aguardando o comando F.");
        }
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.SetActive(false); //some com a barra quando o boss morre ;)
        }
        Destroy(gameObject, 3f);
    }
}
