using UnityEngine;

public class ItemFichaBase : ScriptableObject
{
    [Header("Informações Comuns")]
    public string nomeDoItem;
    [TextArea]
    public string descricao;

    [SerializeField] Sprite icone;

}
