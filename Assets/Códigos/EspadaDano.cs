using UnityEngine;

public class EspadaDano : MonoBehaviour
{
    public float danoDaEspada = 25f;

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se a espada colidiu com o objeto que tem o script de vida do inimigo
        VidaInimigo vidaDoMonstro = other.GetComponent<VidaInimigo>();

        if (vidaDoMonstro != null)
        {
            vidaDoMonstro.TomarDano(danoDaEspada);
        }
    }
}