using UnityEngine;
using UnityEngine.UI;

public class Monedas : MonoBehaviour
{
    public CambioNivel cambioNivel;
    public UIManager manager;
    public Text textoMonedas;
    public Text textoPuntos;

    public int monedasPorNivel = 100;
    public int monedasPorTiempo = 5;
    public float cadaSegundos = 3f;
    public int puntosPorEnemigo = 50;

    private int monedas;
    private int puntos;
    private float tiempo;

    private void Update()
    {
        if (cambioNivel.EnCombate())
        {
            ContarTiempoParaMonedas();
        }
    }

    private void ContarTiempoParaMonedas()
    {
        tiempo = tiempo + Time.deltaTime;
        if (tiempo >= cadaSegundos)
        {
            tiempo = tiempo - cadaSegundos;
            Ganar(monedasPorTiempo);
        }
    }

    public void IniciarNivel()
    {
        monedas = monedasPorNivel;
        tiempo = 0f;
        ActualizarTexto();
    }

    public void ReiniciarPuntos()
    {
        puntos = 0;
        ActualizarTexto();
    }

    public void Ganar(int cantidad)
    {
        monedas = monedas + cantidad;
        ActualizarTexto();
    }

    public void SumarPuntos(int cantidad)
    {
        puntos = puntos + cantidad;
        ActualizarTexto();
    }

    public void EnemigoDerrotado(int recompensa)
    {
        Ganar(recompensa);
        SumarPuntos(puntosPorEnemigo);
    }

    public bool Gastar(int cantidad)
    {
        if (monedas < cantidad)
        {
            manager.MostrarMensaje("No tienes monedas suficientes (" + cantidad + ")");
            return false;
        }

        monedas = monedas - cantidad;
        ActualizarTexto();
        return true;
    }

    public int Cantidad()
    {
        return monedas;
    }

    public int Puntos()
    {
        return puntos;
    }

    private void ActualizarTexto()
    {
        if (textoMonedas != null)
        {
            textoMonedas.text = "Monedas: " + monedas;
        }

        if (textoPuntos != null)
        {
            textoPuntos.text = "Puntos: " + puntos;
        }
    }
}
