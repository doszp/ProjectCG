using UnityEngine;

public interface ITomoDano
{
    public float AplicarImpacto(float quantiaDeDano); // Quando acontece um impacto, como um golpe ou explosão
    public float AplicarDano(float quantiaDeDano); // Quando está sendo inflingido dano diretamente, veneno ou algo do tipo
}
