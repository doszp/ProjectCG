using UnityEngine;

public class InimigoControleDeTocha : MonoBehaviour
{

    [SerializeField] ControladorTochaJogador control;

    public void DesligaTocha() 
    {
        control.DesativarTochaJogador();
    }
}
