using UnityEngine;

public class CambioNivel : MonoBehaviour
{
    public Horda[] hordas;
    public UIManager manager;
    public UIJuegoInicio juegoInicio;
    public Monedas monedas;
    public Shooter shooter;

    private int nivel = 0;
    private bool buscandoImagen = false;
    private bool enCombate = false;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    private void Update()
    {
        Horda horda = hordas[nivel];

        if (buscandoImagen)
        {
            if (horda.SeVe())
            {
                juegoInicio.MostrarComenzar();
            }
            else
            {
                juegoInicio.Comenzar();
            }
            return;
        }

        if (!enCombate)
        {
            return;
        }

        if (!horda.ObtenerTorre().EstaViva())
        {
            enCombate = false;
            horda.Detener();
            return;
        }

        if (horda.Terminada())
        {
            enCombate = false;
            if (nivel >= hordas.Length - 1)
            {
                manager.MostrarVictoria();
            }
            else
            {
                manager.MostrarAsaltoCompletado();
            }
        }
    }

    public void Reiniciar()
    {
        manager.ReiniciarPartida();
        monedas.ReiniciarPuntos();
        nivel = 0;
        BuscarImagen();
    }

    public void Comenzar()
    {
        if (!buscandoImagen || !hordas[nivel].SeVe())
        {
            return;
        }

        buscandoImagen = false;
        enCombate = true;
        juegoInicio.Comenzar();
        hordas[nivel].Iniciar();
        manager.MostrarMensaje("Defiende tu torre");
    }

    public void Siguiente()
    {
        manager.ReiniciarPartida();
        nivel++;
        BuscarImagen();
    }

    public void Reintentar()
    {
        manager.ReiniciarPartida();
        BuscarImagen();
    }

    private void BuscarImagen()
    {
        enCombate = false;
        buscandoImagen = true;
        monedas.IniciarNivel();
        shooter.Reiniciar();
        manager.MostrarMensaje("Busca la imagen: " + hordas[nivel].nombre);
    }

    public bool EnCombate()
    {
        return enCombate;
    }

    public Horda HordaActual()
    {
        return hordas[nivel];
    }

    public int Nivel()
    {
        return nivel;
    }

    public int TotalNiveles()
    {
        return hordas.Length;
    }
}
