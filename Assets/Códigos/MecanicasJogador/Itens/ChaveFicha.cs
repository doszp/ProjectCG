using UnityEngine;

[CreateAssetMenu(fileName = "ChaveFicha", menuName = "Item/Chave")]
public class ChaveFicha : ItemFichaBase
{
    [SerializeField] long id;

    [ContextMenu("Gerar ID unico")]
    private void IDgeneration()
    {
        id = System.DateTime.Now.Ticks;
    }
}
