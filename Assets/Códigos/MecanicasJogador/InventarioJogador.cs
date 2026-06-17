using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventarioJogador : MonoBehaviour
{
    [SerializeField] List<ItemFichaBase> inventario;

    public void AddItem(ItemFichaBase item) 
    {
        inventario.Add(item);
    }

    public void RemoveItem(ItemFichaBase item) 
    {
        inventario.Remove(item);
    }
}