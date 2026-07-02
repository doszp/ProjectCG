using System.Collections.Generic;
using UnityEngine;

public class ReviverInimigo : MonoBehaviour
{
    [Header("Configuração de Inimigos")]
    [Tooltip("Arraste os inimigos que possuem o script VidaInimiga para cá.")]
    public List<VidaInimiga> listaDeInimigos = new List<VidaInimiga>();

    public void ReviverLocal()
    {
        // Procura o script VidaInimigo colado neste mesmo objeto
        VidaInimiga vidaLocal = GetComponent<VidaInimiga>();

        if (vidaLocal != null)
        {
            vidaLocal.Reviver();
            Debug.Log("O inimigo (" + gameObject.name + ") reviveu a si mesmo!");
        }
        else
        {
            Debug.LogWarning("Erro: Não há script 'VidaInimigo' colado no objeto " + gameObject.name);
        }
    }

    public void ReviverEspecifico(int indiceDoInimigo)
    {
        // Verifica se o número passado existe na lista (lembrando que listas começam no 0)
        if (indiceDoInimigo >= 0 && indiceDoInimigo < listaDeInimigos.Count)
        {
            VidaInimiga inimigo = listaDeInimigos[indiceDoInimigo];

            if (inimigo != null)
            {
                inimigo.Reviver();
                Debug.Log("Inimigo " + indiceDoInimigo + " (" + inimigo.gameObject.name + ") foi revivido!");
            }
        }
        else
        {
            Debug.LogWarning("Erro: Não existe nenhum inimigo na posição " + indiceDoInimigo + " da lista.");
        }
    }

    public void ReviverAleatorio()
    {
        // Verifica se a lista não está vazia para não causar erros
        if (listaDeInimigos.Count > 0)
        {
            // Sorteia um número de 0 até o tamanho total da lista
            int indiceSorteado = Random.Range(0, listaDeInimigos.Count);

            VidaInimiga inimigoSorteado = listaDeInimigos[indiceSorteado];

            if (inimigoSorteado != null)
            {
                inimigoSorteado.Reviver();
                Debug.Log("Inimigo aleatório revivido: " + inimigoSorteado.gameObject.name);
            }
        }
        else
        {
            Debug.LogWarning("Não há inimigos na lista para sortear!");
        }
    }

    public void ReviverTodos()
    {
        if (listaDeInimigos.Count > 0)
        {
            // Passa por cada inimigo que está dentro da lista
            foreach (VidaInimiga inimigo in listaDeInimigos)
            {
                if (inimigo != null)
                {
                    inimigo.Reviver();
                }
            }
            Debug.Log("Todos os inimigos da lista foram revividos!");
        }
        else
        {
            Debug.LogWarning("A lista de inimigos está vazia!");
        }
    }
}