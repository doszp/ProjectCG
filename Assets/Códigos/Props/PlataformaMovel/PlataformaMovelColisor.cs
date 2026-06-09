using UnityEngine;

public class PlataformaMovelColisor : MonoBehaviour
{
    [SerializeField] PlataformaMovel plataformaMovel; // Referência para a plataforma móvel; Certifique-se de atribuir isso no Inspector
    public PlataformaMovel PlataformaMovel => plataformaMovel; // Propriedade para acessar a plataforma móvel associada a este colisor
}
