using UnityEngine;

public class EspadaDano : MonoBehaviour
{
    public float danoDaEspada = 25f;

    private void OnTriggerEnter(Collider other)
    {
        //verifica se espada colidiu com objeto inimigo
        VidaInimigo vidaDoMonstro = other.GetComponent<VidaInimigo>();

        if (vidaDoMonstro != null)
        {
            vidaDoMonstro.TomarDano(danoDaEspada);
        }
    }
}