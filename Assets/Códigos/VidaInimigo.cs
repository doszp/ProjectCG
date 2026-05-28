using UnityEngine;
using UnityEngine.UI; 

public class VidaInimigo : MonoBehaviour
{
    public float vidaMaxima = 100f;
    private float vidaAtual;
    private Animator anim;
    private bool estaMorto = false;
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
        //barra de vida flutuante sempre para a câmera do jogador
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
            anim.SetTrigger("Hit"); 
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

        Destroy(gameObject, 3f); //monstro some em 3 segundos
    }
}