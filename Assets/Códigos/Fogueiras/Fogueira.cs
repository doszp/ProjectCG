using UnityEngine;

public class Fogueira : MonoBehaviour, IInteragivel, IFonteDeLuz
{
    [SerializeField] private GameObject luzFogueira;
    [SerializeField] private Light luzFogueiraLight;
    [SerializeField] private float IntensidadeIluminacaoFinal; // A intensidade da Light luzFogueiraLight depois da animação de acender
    [SerializeField] private float IntensidadeLuzParaMecanica; // A intensidade de luz que a fogueira tem para os cálcuos de desaparecimentos de plataformas, atordoamento de inimigos, etc.
    [SerializeField] private Checkpoint checkpointRelacionado; // Qual o checkpoint que essa fogueira está bindada
    [SerializeField] private SphereCollider colliderIluminação; // O colisor para calcular os efeitos da iluminação nessa área
    [SerializeField] private float RaioIluminacao; // O raio da iluminação da fogueira, usado para o cálculo do colisor de iluminação        

    [SerializeField] private float TempoParaAcender; // O tempo que a fogueira leva para acender, usado para o cálculo do Lerp da cor da luz e da ativação do colisor de iluminação    
    [SerializeField] private Color CorInicial;
    [SerializeField] private Color CorFinal;

    [SerializeField] private float velocidadeBlinkLuz;

    [SerializeField] private Vector3 interagivelLabelOffset;
    public Vector3 InteragivelLabelOffset => interagivelLabelOffset;

    [SerializeField] private bool PodeReacenderTochas = false;

    Transform IInteragivel.TransformInteragivel => this.transform;

    public float IntensidadeLuzMecanica => IntensidadeLuzParaMecanica;
    public Transform TransformDaFonte => transform;
    public Fogueira FogueiraRelacionada => this;

    private bool acesa = false;
    public bool Acesa => acesa;

    private Color corAtual;
    private float raioAtualIluminação;
    private float timer_animAcender = 0;
    private float velocidadeAnimAcender = 0;
    private float intensidadeLuz = 0;
    private float blinkSeed; 

    private void Awake()
    {
        colliderIluminação.enabled = false;
        luzFogueira.SetActive(false);
        blinkSeed = Random.Range(0, 100);
    }

    private void Update()
    {
        if (acesa == false)
            return;

        if (timer_animAcender < TempoParaAcender)
        {
            velocidadeAnimAcender = -Mathf.Log(1 - 0.999f) / TempoParaAcender;

            corAtual = Color.Lerp(corAtual, CorFinal, 1 - Mathf.Exp(-velocidadeAnimAcender * Time.deltaTime));
            raioAtualIluminação = Mathf.Lerp(raioAtualIluminação, RaioIluminacao, 1 - Mathf.Exp(-velocidadeAnimAcender * Time.deltaTime));
            intensidadeLuz = Mathf.Lerp(intensidadeLuz, IntensidadeIluminacaoFinal, 1 - Mathf.Exp(-velocidadeAnimAcender * Time.deltaTime));

            timer_animAcender += Time.deltaTime;
        }

        colliderIluminação.radius = raioAtualIluminação;
        luzFogueiraLight.color = corAtual;        
        luzFogueiraLight.intensity = intensidadeLuz * 0.9f + Mathf.Sin(blinkSeed + Time.realtimeSinceStartup * velocidadeBlinkLuz) * intensidadeLuz * 0.1f;
    }


    public void Interagir(InteracaoJogador acionador)
    {
        if (acesa)
        {

            if (PodeReacenderTochas && acionador.ControladorJogador.gameObject.GetComponent<ControladorTochaJogador>())
            {
                acionador.ControladorJogador.gameObject.GetComponent<ControladorTochaJogador>().AtivarTochaJogador(); // Reacende a tocha do jogador
                acionador.FimDeInteração();
            }

            return;
        }            

        AtivarFogueira(); // Ativa a fogueira, ligando a luz e o colisor de iluminação
        checkpointRelacionado.SetAsCheckpoint(); // Define essa fogueira como o checkpoint atual do jogador

        acionador.FimDeInteração();
    }

    public bool Interagivel(InteracaoJogador acionador)
    {
        if (!acesa && acionador.ControladorJogador.podeAcenderFogueiras && !PodeReacenderTochas)
            return true;

        if (!acesa && acionador.ControladorJogador.podeAcenderFogueiras && PodeReacenderTochas && acionador.ControladorJogador.gameObject.GetComponent<ControladorTochaJogador>().TochaAtiva)
            return true;

        if (acesa && PodeReacenderTochas)
            return true;

        return false;
    }


    private void AtivarFogueira()
    {
        acesa = true;

        colliderIluminação.enabled = true;
        luzFogueira.SetActive(true);
        corAtual = CorInicial;
        raioAtualIluminação = 0;
        intensidadeLuz = 0;
    }

    public void AtivarCompletamente()
    {
        AtivarFogueira();

        corAtual = CorFinal;
        raioAtualIluminação = RaioIluminacao;
        intensidadeLuz = IntensidadeIluminacaoFinal;
        timer_animAcender = TempoParaAcender + 1;
    }

}
