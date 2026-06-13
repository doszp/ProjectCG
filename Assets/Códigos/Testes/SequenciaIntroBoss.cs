using UnityEngine;

public class SequenciaIntroBoss : MonoBehaviour
{
    [Header("Componentes do Combate")]
    [SerializeField] private MovimentoGrade grade;
    [SerializeField] private Boss scriptDoBoss;
    [SerializeField] private float tempoEsperaBoss = 1.5f;

    [Header("Câmeras da Cena")]
    [SerializeField] private GameObject cameraGameplay;  // A câmera que segue o jogador
    [SerializeField] private GameObject cameraIntroBoss; // A câmera nova que vamos criar

    public void IniciarCombate()
    {
        if (grade != null) grade.AtivarGrade();

        // Se você tiver as duas câmeras configuradas:
        if (cameraGameplay != null && cameraIntroBoss != null)
        {
            cameraGameplay.SetActive(false); // Apaga a do jogador
            cameraIntroBoss.SetActive(true);  // Liga a do Boss
        }

        // Espera o tempo para voltar ao normal
        Invoke(nameof(AtivarBossERetornarCamera), tempoEsperaBoss);
    }

    private void AtivarBossERetornarCamera()
    {
        if (scriptDoBoss != null) scriptDoBoss.ActivarBoss();

        // Destroca as câmeras, voltando o controle pro jogador
        if (cameraGameplay != null && cameraIntroBoss != null)
        {
            cameraIntroBoss.SetActive(false);
            cameraGameplay.SetActive(true);
        }
    }
}