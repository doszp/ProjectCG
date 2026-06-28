using UnityEngine;

public class TochaJogador : MonoBehaviour
{

    [SerializeField] Transform transfomLuz;
    [SerializeField] Rigidbody rbLuz;    

    [SerializeField] Transform posPadrão;

    [SerializeField] bool SnappingDaLuz = true;

    [SerializeField] bool rotaçãoParticulas = true;
    [SerializeField] Transform transformParticulas;

    [SerializeField] Light LuzTocha;
    [SerializeField] float intensidadeMaxLuz = 30;

    [SerializeField] float velocidadeBlinkLuz = 2;

    void Update()
    {        
        if (SnappingDaLuz)
            rbLuz.linearVelocity = posPadrão.position - rbLuz.position; 

        if (rotaçãoParticulas)
            transformParticulas.rotation = Quaternion.identity;

        LuzTocha.intensity = intensidadeMaxLuz * 0.9f + Mathf.Sin(Time.realtimeSinceStartup * velocidadeBlinkLuz) * intensidadeMaxLuz * 0.1f;
    }        
}
