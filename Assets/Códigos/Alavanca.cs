using UnityEngine;
using UnityEngine.InputSystem;

public class Alavanca : MonoBehaviour
{
    [SerializeField] MovimentoPlat1 plataforma;
    [SerializeField] bool playerPerto = false;

    [SerializeField] Transform parteQueGira;
    [SerializeField] float angulo = 60f;
    [SerializeField] float velAnimacao = 5f;

    [SerializeField] bool ativada = false;
    [SerializeField] Quaternion rotInicial; // é oq a unity usa p guardar rotacao
    [SerializeField] Quaternion rotFinal;


    void Start() {
        rotInicial = parteQueGira.localRotation;
        rotFinal = rotInicial * Quaternion.Euler(0, 0, angulo);
    }

    void Update()
    {


        if (playerPerto && Keyboard.current.fKey.wasPressedThisFrame && !ativada)
        {
            ativada = true;
            plataforma.ativarPlat();
        }

        if (ativada)
        {
            parteQueGira.localRotation = Quaternion.Lerp(parteQueGira.localRotation, rotFinal, velAnimacao * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider quemBateu)
    {

        if (quemBateu.CompareTag("Player"))
        {
            playerPerto = true;
        }
    }

    void OnTriggerExit(Collider quemSaiu)
    {
        if (quemSaiu.CompareTag("Player"))
        {
            playerPerto = false;
        }
    }
}
