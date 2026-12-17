using UnityEngine;
using UnityEngine.UI;

public class OpcionesTropas : MonoBehaviour
{
    public CambioNivel cambioNivel;
    public Monedas monedas;

    public Personaje guerrero;
    public Personaje ninja;
    public Personaje mago;

    public Button botonGuerrero;
    public Button botonNinja;
    public Button botonMago;

    public float distanciaDeTorre = 0.04f;

    private void Update()
    {
        ActualizarBoton(botonGuerrero, guerrero);
        ActualizarBoton(botonNinja, ninja);
        ActualizarBoton(botonMago, mago);
    }

    public void ComprarGuerrero()
    {
        Comprar(guerrero);
    }

    public void ComprarNinja()
    {
        Comprar(ninja);
    }

    public void ComprarMago()
    {
        Comprar(mago);
    }

    private void Comprar(Personaje prefab)
    {
        if (!cambioNivel.EnCombate() || Time.timeScale == 0f)
        {
            return;
        }

        if (!monedas.Gastar(prefab.datos.coste))
        {
            return;
        }

        Horda horda = cambioNivel.HordaActual();
        Personaje nuevo = Instantiate(prefab, horda.transform);
        nuevo.transform.localPosition = horda.PuntoAlrededorDeTorre(distanciaDeTorre);
        nuevo.equipo = Equipo.Aliado;
    }

    private void ActualizarBoton(Button boton, Personaje prefab)
    {
        boton.interactable = cambioNivel.EnCombate() && monedas.Cantidad() >= prefab.datos.coste;
    }
}
