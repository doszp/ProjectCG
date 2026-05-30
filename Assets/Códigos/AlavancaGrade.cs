using UnityEngine;
using UnityEngine.InputSystem;

public class AlavancaGrade : MonoBehaviour
{
    // Atualizado para conversar com o seu script MovimentoGrade
    [SerializeField] MovimentoGrade gradeAlvo;
    [SerializeField] Boss scriptDoBoss; //adicionada
    [SerializeField] bool playerPerto = false;

    [SerializeField] Transform parteQueGira;
    [SerializeField] float angulo = 60f;
    [SerializeField] float velAnimacao = 5f;

    [SerializeField] bool ativada = false;
    [SerializeField] Quaternion rotInicial;
    [SerializeField] Quaternion rotFinal;

    void Start()
    {
        rotInicial = parteQueGira.localRotation;
        rotFinal = rotInicial * Quaternion.Euler(0, 0, angulo);
    }

    void Update()
    {
        if (playerPerto && Keyboard.current.fKey.wasPressedThisFrame && !ativada)
        {
            ativada = true;

            if (gradeAlvo != null)
            {
                gradeAlvo.AtivarGrade();
            }
            //adicionada
            if (scriptDoBoss != null)
            {
                scriptDoBoss.ActivarBoss();
            }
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