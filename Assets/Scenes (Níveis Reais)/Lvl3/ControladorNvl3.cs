using UnityEngine;

public class ControladorNvl3 : MonoBehaviour
{
    [SerializeField] private VidaInimiga vidaBoss;
    [SerializeField] private GameObject vidaBossUI;
    [SerializeField] private GameObject outro;

    private float timer;

    private void Awake()
    {
        timer = 0;
    }

    private void Update()
    {
        if (vidaBoss.vidaAtual <= 0)
        {
            timer += Time.deltaTime;

            if (timer >= 10f)
            {
                outro.SetActive(true);             
                vidaBossUI.SetActive(false);
            }
        }
    }
}
