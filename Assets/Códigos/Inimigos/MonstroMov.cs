using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;

public class MonstroMov : MonoBehaviour, ITomoDano
{
    [SerializeField] Transform player;

    [SerializeField] float velocidade = 4f;
    [SerializeField] float ataque = 20f;
    [SerializeField] float vida = 100f;
    [SerializeField] GameObject efeitoMortePrefab; //o efeito de morte do monstro q vc queria ;)
    [SerializeField] Animator anim;

    public float VidaAtual => vida; //coloquei essa linha pra acessar com o BarraDeVidaInimigo ;)

    [SerializeField] float distanciaAtq = 1.5f;
    [SerializeField] float distanciaRadar = 15f;
    [SerializeField] float velocidadeGiro = 15f;

    [SerializeField] float tempoEntreAtaques =  2.5f;

    private float proximoAtaqueDisponivel = 0f;
    float anguloAlvo = 90f;

    private bool morto = false;
    private bool atacando = false; //botei pra ele parar de atacar correndo
    bool flip = false;


    Vector3 fixedZ = Vector3.zero;

    void Start()
    {
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
    }

    void Update()
    {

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

        FliparInimigo();
        if (proximoAtaqueDisponivel <= tempoEntreAtaques)
        {
            proximoAtaqueDisponivel += Time.deltaTime;
            atacando = true;
        }
        else atacando = false;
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
        fixedZ.x = transform.position.x;
        fixedZ.y = transform.position.y;
        transform.position = fixedZ;

    }

    private void FliparInimigo()
    {
        Quaternion rotacaoAlvo = Quaternion.Euler(0f, anguloAlvo, 0f);
        bool dirInimigo = transform.position.x < player.position.x;
        
        if (!dirInimigo && !flip)
        {
            //transformModel.Rotate(Vector3.up * 180);
            anguloAlvo = 270f;
            flip = true;
        }
        else if (dirInimigo && flip)
        {
            //transformModel.Rotate(Vector3.up * 180);
            anguloAlvo = 90f;
            flip = false;
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, Time.deltaTime * velocidadeGiro);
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


    private void atacar()
    {

        //adicionei a condição para verificar se o ataque pode ser realizado
        if (proximoAtaqueDisponivel >= tempoEntreAtaques)
        {
            atacando = true;
            anim.SetTrigger("Atacar");
            Debug.Log("Ataquei");
            proximoAtaqueDisponivel = 0;
        }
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

        //instancia o efeito de morte
        if (efeitoMortePrefab != null)
        {
            Instantiate(efeitoMortePrefab, transform.position, Quaternion.identity);
        }

        //coloquei pra sumir depois de 3 segundos q foi morto :) RIP monstrinho, nao iremos esquecer de seu sacrificio
        Destroy(gameObject, 4f);
    }
    
}
