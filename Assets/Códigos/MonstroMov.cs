using UnityEngine;

public class MonstroMov : MonoBehaviour
{
    [SerializeField] Transform player;

    [SerializeField] float velocidade = 4f;
    [SerializeField] float ataque = 50f;

    [SerializeField] float distanciaAtq = 2f;
    [SerializeField] float distanciaRadar = 15f;

    [SerializeField] float tempoEntreAtq = 1f;

    private float proximoAtq = 0f;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null) return;

        float distancia = Vector3.Distance(
            transform.position,
            player.position
        );

        Debug.Log("Distancia: " + distancia + " | Radar: " + distanciaRadar + " | Ataque: " + distanciaAtq);

        // player fora do radar
        if (distancia > distanciaRadar)
        {
            anim.SetBool("Corre", false);
            return;
        }

        // player dentro do radar mas longe do ataque
        if (distancia > distanciaAtq)
        {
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
        else
        {
            Debug.Log("ChamandoAtacar");
            anim.SetBool("Corre", false);
            atacar();
        }
    }

    private void atacar()
    {
        if (Time.time < proximoAtq) return;

        VidaPersonagem vidaPlayer =
            player.GetComponent<VidaPersonagem>();

        if (vidaPlayer != null)
        {
            anim.SetTrigger("Atacar");

            vidaPlayer.ReceberDano(ataque);

            proximoAtq = Time.time + tempoEntreAtq;

            Debug.Log("Ataquei");
        }
    }
}
