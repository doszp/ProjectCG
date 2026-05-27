using UnityEngine;

public class AtaqueJogador : MonoBehaviour
{
    public float quantidadeDano = 25f;

    private void OnTriggerEnter(Collider other)
    {
        // Usamos as duas barras // para desativar temporariamente essas linhas.
        // Assim o Unity não tenta procurar o código que ainda não existe!

        // VidaInimigo vidaDoMonstro = other.GetComponent<VidaInimigo>();

        // if (vidaDoMonstro != null)
        // {
        //     vidaDoMonstro.ReceberDano(quantidadeDano); 
        //     Debug.Log("A espada acertou o monstro!");
        // }

        // Isso aqui vai avisar no Console se a espada encostar em qualquer coisa:
        Debug.Log("A espada encostou em: " + other.name);
    }
}