using UnityEngine;

public class MovimentoPlat1 : MonoBehaviour
{
    [SerializeField] Transform localFinal;
    [SerializeField] float speed = 4;
    [SerializeField] Rigidbody rb;
    [SerializeField] Vector3 novaPosicao;
    public bool podeMover = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()// pq vou usar o rigidbody, e o fixedupdate é mais recomendado para isso pq ele é chamado em ijntervalos fixos, nao fps
    {
        if (podeMover)
        {
            novaPosicao = Vector3.MoveTowards(rb.position, localFinal.position, speed * Time.fixedDeltaTime);
            rb.MovePosition(novaPosicao);
        }
    }

    public void ativarPlat()
    {
        podeMover = true;
    }

    
}
