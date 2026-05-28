using UnityEngine;
using UnityEngine.UI; // Importante para reconhecer componentes de UI!

public class VidaInimigo : MonoBehaviour
{
    public float vidaMaxima = 100f;
    private float vidaAtual;
    private Animator anim;
    private bool estaMorto = false;

    // Campo onde vamos arrastar a imagem do Preenchimento vermelha
    public Image imagemPreenchimento;

    private Camera cameraPrincipal;

    void Start()
    {
        vidaAtual = vidaMaxima;
        anim = GetComponent<Animator>();
        cameraPrincipal = Camera.main;

        AtualizarInterfaceVida();
    }

    void Update()
    {
        // Faz a barra de vida flutuante girar e olhar sempre para a câmera do jogador
        if (imagemPreenchimento != null && cameraPrincipal != null)
        {
            Transform canvasTransform = imagemPreenchimento.transform.parent.parent;
            canvasTransform.LookAt(canvasTransform.position + cameraPrincipal.transform.rotation * Vector3.forward, cameraPrincipal.transform.rotation * Vector3.up);
        }
    }

    public void TomarDano(float quantidade)
    {
        if (estaMorto) return;

        vidaAtual -= quantidade;
        vidaAtual = Mathf.Clamp(vidaAtual, 0f, vidaMaxima);
        Debug.Log("Monstro tomou dano! Vida atual: " + vidaAtual);

        AtualizarInterfaceVida();

        if (anim != null)
        {
            anim.SetTrigger("Hit"); // Ativa animação de sentindo dor, se houver
        }

        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    void AtualizarInterfaceVida()
    {
        if (imagemPreenchimento != null)
        {
            // Define o preenchimento da barra baseado na porcentagem de vida (entre 0 e 1)
            imagemPreenchimento.fillAmount = vidaAtual / vidaMaxima;
        }
    }

    void Morrer()
    {
        estaMorto = true;
        Debug.Log("Monstro morreu!");

        if (anim != null)
        {
            anim.SetTrigger("Morrer");
        }

        Destroy(gameObject, 3f); // Some com o monstro após 3 segundos
    }
}