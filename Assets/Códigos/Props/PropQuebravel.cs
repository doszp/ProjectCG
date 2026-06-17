using UnityEngine;

public class PropQuebravel : MonoBehaviour, ITomoDano
{
    [SerializeField] private float HP = 50f;
    [SerializeField] private GameObject modeloDoObjeto;
    [SerializeField] private Collider colliderDoProp;

    public float AplicarDano(float quantiaDeDano)
    {
        return ReceberDano(quantiaDeDano);
    }

    public float AplicarImpacto(float quantiaDeDano)
    {
        return ReceberDano(quantiaDeDano);
    }

    private float ReceberDano(float quantiaDeDano)
    {        
        HP = Mathf.Clamp(HP - quantiaDeDano, 0f, HP); 

        if (HP <= 0f)
        {
            QuebrarProp();
        }

        return quantiaDeDano; // Retorna o dano aplicado
    }

    private void QuebrarProp()
    {
        if (modeloDoObjeto != null)
        {
            modeloDoObjeto.SetActive(false); // Esconde o modelo do objeto

        }

        if (colliderDoProp != null)
        {
            colliderDoProp.enabled = false; // Desativa o collider para evitar interações futuras
        }
        
        // TODO: Adicionar possíveis partículas de quebra, sons, etc.
    }
}
