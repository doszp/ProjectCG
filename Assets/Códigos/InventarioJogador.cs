using UnityEngine;

public class InventarioJogador : MonoBehaviour
{
    //guarda se o jogador conseguiu a chave do Boss
    public bool temChaveProximaFase = false;

    public void GanharChaveFase()
    {
        temChaveProximaFase = true;
        Debug.Log("Jogador pegou a chave da Segunda Fase! Uhul ;)");
    }
}