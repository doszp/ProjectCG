using UnityEngine;

public class ControladorTochaJogador : MonoBehaviour
{
    [SerializeField] private bool tochaAtiva = true;
    public bool TochaAtiva => tochaAtiva;

    [SerializeField] public bool DesativarTochaAleatoriamente = false;
    [SerializeField] private float tempoMinimoDesativarTocha = 2f;
    [SerializeField] private float tempoMaximoDesativarTocha = 4.5f;
    [SerializeField] private bool usarIluminacaoSecundaria = false;

    [SerializeField] private GameObject IluminaçãoJogador;
    [SerializeField] private GameObject IluminçãoJogadorFogoVFX;
    [SerializeField] private GameObject IluminaçãoSecundária;

    private float timer = 0;
    private float proxDesativação;

    private bool jogadorDentroDaLuz = false;


    private void Awake()
    {
        timer = 0;
        proxDesativação = Random.Range(tempoMinimoDesativarTocha, tempoMaximoDesativarTocha);

        if (tochaAtiva)
        {
            AtivarTochaJogador();
        }
        else
        {
            DesativarTochaJogador();
        }
    }

    private void Update()
    {        
        if (!tochaAtiva)
        {
            if (jogadorDentroDaLuz)
            {
                IluminaçãoSecundária.SetActive(false);
            }
            else if (usarIluminacaoSecundaria)
            {
                IluminaçãoSecundária.SetActive(true);
            }
        }

        if (DesativarTochaAleatoriamente)
        {
            timer += Time.deltaTime;

            if (timer >= proxDesativação && tochaAtiva)
            {
                DesativarTochaJogador();
            }
        }
    }

    public void AtivarTochaJogador()
    {
        tochaAtiva = true;
        timer = 0;
        proxDesativação = Random.Range(tempoMinimoDesativarTocha, tempoMaximoDesativarTocha);

        IluminaçãoJogador.SetActive(true);
        IluminçãoJogadorFogoVFX.SetActive(true);

        IluminaçãoSecundária.SetActive(false);        
    }

    public void DesativarTochaJogador()
    {
        tochaAtiva = false;

        IluminaçãoJogador.SetActive(false);
        IluminçãoJogadorFogoVFX.SetActive(false);

        IluminaçãoSecundária.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IFonteDeLuz fonteLuz))
        {
            jogadorDentroDaLuz = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out IFonteDeLuz fonteLuz))
        {
            jogadorDentroDaLuz = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out IFonteDeLuz fonteLuz))
        {
            jogadorDentroDaLuz = false;
        }
    }

}
